namespace HardwareInfo.Disk;

using System.Runtime.InteropServices;
using System.Text;

using Microsoft.Win32.SafeHandles;

using static HardwareInfo.Disk.Helper;
using static HardwareInfo.Disk.NativeMethods;

internal sealed record StorageDescriptor(BusType BusType, bool Removable, string SerialNumber, string FirmwareRevision);

internal static class DiskDevice
{
    private const int PropertyBufferSize = 1024;

    private const int InitialPartitionCount = 16;

    private const int InitialExtentCount = 4;

    private static readonly int DescriptorSize = Marshal.SizeOf<STORAGE_DEVICE_DESCRIPTOR>();

    private static readonly int LayoutHeaderSize = Marshal.SizeOf<DRIVE_LAYOUT_INFORMATION_EX>();
    private static readonly int PartitionSize = Marshal.SizeOf<PARTITION_INFORMATION_EX>();

    private static readonly int ExtentsHeaderSize = Marshal.SizeOf<VOLUME_DISK_EXTENTS>();
    private static readonly int ExtentSize = Marshal.SizeOf<DISK_EXTENT>();

    //------------------------------------------------------------------------
    // Plug and Play
    //------------------------------------------------------------------------

    public static string[] GetInterfacePaths()
    {
        while (true)
        {
            var ret = CM_Get_Device_Interface_List_Size(out var length, in GUID_DEVINTERFACE_DISK, IntPtr.Zero, 0);
            if (ret == CR_SUCCESS)
            {
                var buffer = new char[length];
                ret = CM_Get_Device_Interface_List(in GUID_DEVINTERFACE_DISK, IntPtr.Zero, buffer, length, 0);
                if (ret == CR_SUCCESS)
                {
                    return new string(buffer).Split('\0', StringSplitOptions.RemoveEmptyEntries);
                }
            }

            if (ret != CR_BUFFER_SMALL)
            {
                throw new InvalidOperationException($"Failed to get device interface list. error=[{ret}]");
            }
        }
    }

    public static string GetInstanceId(string interfacePath)
    {
        Span<byte> buffer = stackalloc byte[PropertyBufferSize];
        var size = (uint)buffer.Length;
        return (CM_Get_Device_Interface_Property(interfacePath, in DEVPKEY_Device_InstanceId, out var type, buffer, ref size, 0) == CR_SUCCESS) && (type == DEVPROP_TYPE_STRING)
            ? ToText(buffer[..(int)size])
            : string.Empty;
    }

    public static string GetFriendlyName(uint devInst)
    {
        Span<byte> buffer = stackalloc byte[PropertyBufferSize];
        var size = (uint)buffer.Length;
        return (CM_Get_DevNode_Property(devInst, in DEVPKEY_Device_FriendlyName, out var type, buffer, ref size, 0) == CR_SUCCESS) && (type == DEVPROP_TYPE_STRING)
            ? ToText(buffer[..(int)size])
            : string.Empty;
    }

    private static string ToText(ReadOnlySpan<byte> value) =>
        new(MemoryMarshal.Cast<byte, char>(value).TrimEnd('\0'));

    //------------------------------------------------------------------------
    // Device
    //------------------------------------------------------------------------

    public static StorageDescriptor? GetDescriptor(SafeFileHandle handle)
    {
        var query = new STORAGE_PROPERTY_QUERY
        {
            PropertyId = STORAGE_PROPERTY_ID.StorageDeviceProperty,
            QueryType = STORAGE_QUERY_TYPE.PropertyStandardQuery
        };
        var header = default(STORAGE_DEVICE_DESCRIPTOR_HEADER);
        if (!DeviceIoControl(handle, IOCTL_STORAGE_QUERY_PROPERTY, ref query, Marshal.SizeOf<STORAGE_PROPERTY_QUERY>(), ref header, Marshal.SizeOf<STORAGE_DEVICE_DESCRIPTOR_HEADER>(), out _, IntPtr.Zero))
        {
            return null;
        }

        return ParseDescriptor(ReadDescriptor(handle, query, header.Size));
    }

    private static ReadOnlySpan<byte> ReadDescriptor(SafeFileHandle handle, STORAGE_PROPERTY_QUERY query, uint size)
    {
        var buffer = new byte[size];
        fixed (byte* ptr = buffer)
        {
            return DeviceIoControl(handle, IOCTL_STORAGE_QUERY_PROPERTY, ref query, Marshal.SizeOf<STORAGE_PROPERTY_QUERY>(), (nint)ptr, size, out var returned, IntPtr.Zero)
                ? buffer.AsSpan(0, (int)returned)
                : [];
        }
    }

    internal static StorageDescriptor? ParseDescriptor(ReadOnlySpan<byte> data)
    {
        if (data.Length < DescriptorSize)
        {
            return null;
        }

        var descriptor = MemoryMarshal.Read<STORAGE_DEVICE_DESCRIPTOR>(data);
        return new StorageDescriptor(
            (BusType)descriptor.BusType,
            descriptor.RemovableMedia,
            ReadText(data, descriptor.SerialNumberOffset),
            ReadText(data, descriptor.ProductRevisionOffset));
    }

    private static string ReadText(ReadOnlySpan<byte> data, uint offset)
    {
        if ((offset == 0) || (offset >= data.Length))
        {
            return string.Empty;
        }

        var value = data[(int)offset..];
        var end = value.IndexOf((byte)0);
        return Encoding.ASCII.GetString(end >= 0 ? value[..end] : value);
    }

    //------------------------------------------------------------------------
    // Partition
    //------------------------------------------------------------------------

    public static List<PARTITION_INFORMATION_EX> GetPartitions(string devicePath)
    {
        using var handle = OpenDevice(devicePath, 0);
        return handle.IsInvalid ? [] : GetPartitions(handle);
    }

    public static List<PARTITION_INFORMATION_EX> GetPartitions(SafeFileHandle handle) =>
        ParsePartitions(ReadList(handle, IOCTL_DISK_GET_DRIVE_LAYOUT_EX, LayoutHeaderSize + (PartitionSize * InitialPartitionCount)));

    internal static List<PARTITION_INFORMATION_EX> ParsePartitions(ReadOnlySpan<byte> data)
    {
        var list = new List<PARTITION_INFORMATION_EX>();
        if (data.Length >= LayoutHeaderSize)
        {
            var count = MemoryMarshal.Read<DRIVE_LAYOUT_INFORMATION_EX>(data).PartitionCount;
            foreach (var entry in MemoryMarshal.Cast<byte, PARTITION_INFORMATION_EX>(data[LayoutHeaderSize..]))
            {
                if (count-- == 0)
                {
                    break;
                }

                if (IsTarget(entry))
                {
                    list.Add(entry);
                }
            }
        }

        return list;
    }

    private static bool IsTarget(PARTITION_INFORMATION_EX entry) =>
        entry.PartitionStyle == PARTITION_STYLE.PartitionStyleGpt
            ? entry.GptPartitionType != PARTITION_MSFT_RESERVED_GUID
            : entry.MbrPartitionType is not (PARTITION_ENTRY_UNUSED or PARTITION_EXTENDED or PARTITION_XINT13_EXTENDED);

    //------------------------------------------------------------------------
    // Volume
    //------------------------------------------------------------------------

    public static List<DISK_EXTENT> GetExtents(string volumePath)
    {
        using var handle = OpenDevice(volumePath, 0);
        return handle.IsInvalid ? [] : ParseExtents(ReadList(handle, IOCTL_VOLUME_GET_VOLUME_DISK_EXTENTS, ExtentsHeaderSize + (ExtentSize * InitialExtentCount)));
    }

    internal static List<DISK_EXTENT> ParseExtents(ReadOnlySpan<byte> data)
    {
        var list = new List<DISK_EXTENT>();
        if (data.Length >= ExtentsHeaderSize)
        {
            var count = MemoryMarshal.Read<VOLUME_DISK_EXTENTS>(data).NumberOfDiskExtents;
            foreach (var entry in MemoryMarshal.Cast<byte, DISK_EXTENT>(data[ExtentsHeaderSize..]))
            {
                if (count-- == 0)
                {
                    break;
                }

                list.Add(entry);
            }
        }

        return list;
    }

    internal static bool Contains(uint diskNumber, PARTITION_INFORMATION_EX partition, DISK_EXTENT extent) =>
        (extent.DiskNumber == diskNumber) &&
        (extent.StartingOffset >= partition.StartingOffset) &&
        (extent.StartingOffset < partition.StartingOffset + partition.PartitionLength);

    //------------------------------------------------------------------------
    // Helper
    //------------------------------------------------------------------------

    private static ReadOnlySpan<byte> ReadList(SafeFileHandle handle, uint code, int size)
    {
        while (true)
        {
            var buffer = new byte[size];
            fixed (byte* ptr = buffer)
            {
                if (DeviceIoControl(handle, code, IntPtr.Zero, 0, (nint)ptr, size, out var returned, IntPtr.Zero))
                {
                    return buffer.AsSpan(0, (int)returned);
                }
            }

            if (Marshal.GetLastPInvokeError() is not (ERROR_INSUFFICIENT_BUFFER or ERROR_MORE_DATA))
            {
                return [];
            }

            size *= 2;
        }
    }
}
