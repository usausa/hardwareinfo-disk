namespace HardwareInfo.Disk;

using System.Runtime.InteropServices;
using System.Runtime.Versioning;

using Microsoft.Win32.SafeHandles;

using static HardwareInfo.Disk.Helper;
using static HardwareInfo.Disk.NativeMethods;

[SupportedOSPlatform("windows")]
public static class DiskInfo
{
    public static IReadOnlyList<IDiskInfo> GetInformation()
    {
        var list = new List<IDiskInfo>();
        try
        {
            foreach (var info in DiskDevice.GetInterfacePaths().Select(ReadInformation).OfType<DiskInfoGeneric>())
            {
                list.Add(info);

                // Virtual
                if (IsVirtualDisk(info.Model))
                {
                    info.SmartType = SmartType.Unsupported;
                    info.Smart = SmartUnsupported.Default;
                    continue;
                }

                // NVMe
                if (info.BusType is BusType.Nvme)
                {
                    var smart = new SmartNvme(info.DeviceId);
                    if (smart.Update() || (smart.LastError == ERROR_ACCESS_DENIED))
                    {
                        info.Smart = smart;
                        info.SmartType = SmartType.Nvme;
                        continue;
                    }

                    smart.Dispose();
                }

                // ATA
                else if (info.BusType is BusType.Ata or BusType.Sata)
                {
                    var smart = new SmartGeneric(info.DeviceId, (byte)info.Index);
                    if (smart.Update() || (smart.LastError == ERROR_ACCESS_DENIED))
                    {
                        info.Smart = smart;
                        info.SmartType = SmartType.Generic;
                        continue;
                    }

                    smart.Dispose();
                }

                // USB
                else if (info.BusType is BusType.Usb)
                {
                    var smart = new SmartUsb(info.DeviceId);
                    if (smart.Update() || (smart.LastError == ERROR_ACCESS_DENIED))
                    {
                        info.Smart = smart;
                        info.SmartType = SmartType.Generic;
                        continue;
                    }

                    smart.Dispose();
                }

                info.SmartType = SmartType.Unsupported;
                info.Smart = SmartUnsupported.Default;
            }

            list.Sort(IndexComparison);

            return list;
        }
        catch
        {
            foreach (var disk in list)
            {
                disk.Dispose();
            }
            throw;
        }
    }

    private static int IndexComparison(IDiskInfo x, IDiskInfo y) => (int)x.Index - (int)y.Index;

    // ReSharper disable StringLiteralTypo
    private static bool IsVirtualDisk(string model) =>
        model.StartsWith("Virtual HD", StringComparison.OrdinalIgnoreCase) ||
        model.StartsWith("VMware Virtual", StringComparison.OrdinalIgnoreCase) ||
        model.StartsWith("QEMU", StringComparison.OrdinalIgnoreCase) ||
        model.Contains("VirtIO", StringComparison.OrdinalIgnoreCase);
    // ReSharper restore StringLiteralTypo

    //------------------------------------------------------------------------
    // Helper
    //------------------------------------------------------------------------

    private static DiskInfoGeneric? ReadInformation(string interfacePath)
    {
        // Query only access (no administrator privilege required)
        using var handle = OpenDevice(interfacePath, 0);
        if (handle.IsInvalid)
        {
            return null;
        }

        var number = default(STORAGE_DEVICE_NUMBER);
        if (!DeviceIoControl(handle, IOCTL_STORAGE_GET_DEVICE_NUMBER, IntPtr.Zero, 0, (nint)(&number), sizeof(STORAGE_DEVICE_NUMBER), out _, IntPtr.Zero))
        {
            return null;
        }

        var instanceId = DiskDevice.GetInstanceId(interfacePath);
        _ = CM_Locate_DevNode(out var devInst, instanceId, 0);
        var descriptor = DiskDevice.GetDescriptor(handle);

        var geometry = default(DISK_GEOMETRY_EX);
        _ = DeviceIoControl(handle, IOCTL_DISK_GET_DRIVE_GEOMETRY_EX, IntPtr.Zero, 0, (nint)(&geometry), sizeof(DISK_GEOMETRY_EX), out _, IntPtr.Zero);

        return new DiskInfoGeneric
        {
            Index = number.DeviceNumber,
            DeviceId = $@"\\.\PHYSICALDRIVE{number.DeviceNumber}",
            PnpDeviceId = instanceId.ToUpperInvariant(),
            Status = GetStatus(handle, devInst),
            Model = DiskDevice.GetFriendlyName(devInst),
            SerialNumber = descriptor?.SerialNumber ?? string.Empty,
            FirmwareRevision = descriptor?.FirmwareRevision ?? string.Empty,
            Size = (ulong)geometry.DiskSize,
            PhysicalBlockSize = GetPhysicalBlockSize(handle),
            BytesPerSector = geometry.BytesPerSector,
            SectorsPerTrack = geometry.SectorsPerTrack,
            TracksPerCylinder = geometry.TracksPerCylinder,
            TotalHeads = geometry.TracksPerCylinder,
            TotalCylinders = (ulong)geometry.Cylinders,
            TotalTracks = (ulong)geometry.Cylinders * geometry.TracksPerCylinder,
            TotalSectors = geometry.BytesPerSector > 0 ? (ulong)geometry.DiskSize / geometry.BytesPerSector : 0,
            Partitions = (uint)DiskDevice.GetPartitions(handle).Count,
            Removable = descriptor?.Removable ?? false,
            BusType = descriptor?.BusType ?? BusType.Unknown
        };
    }

    private static string GetStatus(SafeFileHandle handle, uint devInst)
    {
        if ((CM_Get_DevNode_Status(out var status, out _, devInst, 0) == CR_SUCCESS) && ((status & DN_HAS_PROBLEM) != 0))
        {
            return "Error";
        }

        var failure = default(STORAGE_PREDICT_FAILURE);
        return DeviceIoControl(handle, IOCTL_STORAGE_PREDICT_FAILURE, IntPtr.Zero, 0, (nint)(&failure), sizeof(STORAGE_PREDICT_FAILURE), out _, IntPtr.Zero) && (failure.PredictFailure != 0)
            ? "Pred Fail"
            : "OK";
    }

    private static uint GetPhysicalBlockSize(SafeFileHandle handle)
    {
        var query = new STORAGE_PROPERTY_QUERY
        {
            PropertyId = STORAGE_PROPERTY_ID.StorageAccessAlignmentProperty,
            QueryType = STORAGE_QUERY_TYPE.PropertyStandardQuery
        };

        var alignment = default(STORAGE_ACCESS_ALIGNMENT_DESCRIPTOR);
        if (DeviceIoControl(handle, IOCTL_STORAGE_QUERY_PROPERTY, ref query, Marshal.SizeOf<STORAGE_PROPERTY_QUERY>(), ref alignment, Marshal.SizeOf<STORAGE_ACCESS_ALIGNMENT_DESCRIPTOR>(), out _, IntPtr.Zero))
        {
            return alignment.BytesPerPhysicalSector;
        }

        return 0;
    }
}
