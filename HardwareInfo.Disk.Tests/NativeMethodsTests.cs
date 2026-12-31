namespace HardwareInfo.Disk;

using System.Runtime.InteropServices;

using static HardwareInfo.Disk.NativeMethods;

public sealed class NativeMethodsTests
{
    public static TheoryData<Type, int> Structures => new()
    {
        { typeof(STORAGE_DEVICE_NUMBER), 12 },
        { typeof(STORAGE_PREDICT_FAILURE), 516 },
        { typeof(STORAGE_DEVICE_DESCRIPTOR), 36 },
        { typeof(STORAGE_ACCESS_ALIGNMENT_DESCRIPTOR), 28 },
        { typeof(STORAGE_PROTOCOL_SPECIFIC_DATA), 40 },
        { typeof(DISK_GEOMETRY_EX), 32 },
        { typeof(DRIVE_LAYOUT_INFORMATION_EX), 48 },
        { typeof(PARTITION_INFORMATION_EX), 144 },
        { typeof(VOLUME_DISK_EXTENTS), 8 },
        { typeof(DISK_EXTENT), 24 },
        { typeof(IDEREGS), 8 },
        { typeof(SENDCMDINPARAMS), 33 },
        { typeof(STATUSCMDOUTPARAMS), 24 },
        { typeof(SMART_ATTRIBUTE), 12 },
        { typeof(SMART_THRESHOLD), 12 },
        { typeof(NVME_HEALTH_INFO_LOG), 512 }
    };

    [Theory]
    [MemberData(nameof(Structures))]
    public void StructureSizeMatchesWindowsSdk(Type type, int expected) =>
        Assert.Equal(expected, Marshal.SizeOf(type));
}
