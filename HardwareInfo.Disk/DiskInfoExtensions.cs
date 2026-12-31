namespace HardwareInfo.Disk;

using System.Runtime.Versioning;

using static HardwareInfo.Disk.NativeMethods;

[SupportedOSPlatform("windows")]
public static class DiskInfoExtensions
{
    public static IEnumerable<PartitionInfo> GetPartitions(this IDiskInfo disk)
    {
        var volumes = GetVolumes();
        var index = 0u;
        foreach (var entry in DiskDevice.GetPartitions(disk.DeviceId))
        {
            var deviceId = $"Disk #{disk.Index}, Partition #{index}";
            var partitionInfo = new PartitionInfo
            {
                Index = index,
                DeviceId = deviceId,
                Name = deviceId,
                Size = (ulong)entry.PartitionLength
            };

            foreach (var (drive, extents) in volumes)
            {
                if (extents.Exists(x => DiskDevice.Contains(disk.Index, entry, x)))
                {
                    partitionInfo.AddDrive(CreateDrive(partitionInfo, drive));
                }
            }

            yield return partitionInfo;
            index++;
        }
    }

    private static List<(System.IO.DriveInfo Drive, List<DISK_EXTENT> Extents)> GetVolumes() =>
        System.IO.DriveInfo.GetDrives()
            .Where(static x => x.DriveType is DriveType.Fixed or DriveType.Removable)
            .Select(static x => (x, DiskDevice.GetExtents($@"\\.\{x.Name.TrimEnd('\\')}")))
            .ToList();

    private static DriveInfo CreateDrive(PartitionInfo partition, System.IO.DriveInfo drive)
    {
        var name = drive.Name.TrimEnd('\\');
        var ready = drive.IsReady;
        return new DriveInfo
        {
            Partition = partition,
            DeviceId = name,
            Name = name,
            FileSystem = ready ? drive.DriveFormat : null,
            Size = ready ? (ulong)drive.TotalSize : 0,
            FreeSpace = ready ? (ulong)drive.TotalFreeSpace : 0
        };
    }

    public static IEnumerable<DriveInfo> GetDrives(this IDiskInfo disk) =>
        disk.GetPartitions().SelectMany(static x => x.Drives);
}
