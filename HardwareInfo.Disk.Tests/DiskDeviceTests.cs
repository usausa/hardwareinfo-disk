namespace HardwareInfo.Disk;

using System.Buffers.Binary;

using static HardwareInfo.Disk.NativeMethods;

public sealed class DiskDeviceTests
{
    private const int PartitionHeaderSize = 48;

    private const int PartitionSize = 144;

    private static readonly Guid BasicData = new("ebd0a0a2-b9e5-4433-87c0-68b6b72699c7");

    private static readonly Guid Reserved = new("e3c9e316-0b5c-4db8-817d-f92df00215ae");

    //--------------------------------------------------------------------------------
    // Descriptor
    //--------------------------------------------------------------------------------

    [Fact]
    public void DescriptorTextsAreRead()
    {
        // Arrange
        var data = CreateDescriptor(64);
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(20), 40);
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(24), 48);
        "FW01"u8.CopyTo(data.AsSpan(40));
        "SERIAL"u8.CopyTo(data.AsSpan(48));

        // Act
        var descriptor = DiskDevice.ParseDescriptor(data);

        // Assert
        Assert.NotNull(descriptor);
        Assert.Equal(BusType.Nvme, descriptor.BusType);
        Assert.True(descriptor.Removable);
        Assert.Equal("FW01", descriptor.FirmwareRevision);
        Assert.Equal("SERIAL", descriptor.SerialNumber);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(8)]
    [InlineData(31)]
    [InlineData(35)]
    public void ShortDescriptorIsRejected(int length) =>
        Assert.Null(DiskDevice.ParseDescriptor(CreateDescriptor(64).AsSpan(0, length)));

    [Theory]
    [InlineData(0u)]
    [InlineData(64u)]
    [InlineData(0xFFFFFFFFu)]
    public void TextOutsideDescriptorIsEmpty(uint offset)
    {
        // Arrange
        var data = CreateDescriptor(64);
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(24), offset);

        // Act
        var descriptor = DiskDevice.ParseDescriptor(data);

        // Assert
        Assert.Equal(string.Empty, descriptor?.SerialNumber);
    }

    private static byte[] CreateDescriptor(int size)
    {
        var data = new byte[size];
        BinaryPrimitives.WriteUInt32LittleEndian(data, 40);
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(4), (uint)size);
        data[10] = 1;
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(28), 17);
        return data;
    }

    //--------------------------------------------------------------------------------
    // Partition
    //--------------------------------------------------------------------------------

    [Fact]
    public void ReservedPartitionIsSkipped()
    {
        // Arrange
        var data = CreateLayout(1, 2, 2);
        WriteGpt(data, 0, 17408, 16759808, Reserved);
        WriteGpt(data, 1, 16777216, 1000186314752, BasicData);

        // Act
        var partitions = DiskDevice.ParsePartitions(data);

        // Assert
        var partition = Assert.Single(partitions);
        Assert.Equal(16777216, partition.StartingOffset);
        Assert.Equal(1000186314752, partition.PartitionLength);
    }

    [Fact]
    public void UnusedAndExtendedEntriesAreSkipped()
    {
        // Arrange
        var data = CreateLayout(0, 8, 8);
        WriteMbr(data, 0, 1048576, 1000, 0x07);
        WriteMbr(data, 1, 2097152, 2000, 0x0F);
        WriteMbr(data, 4, 3145728, 500, 0x83);
        WriteMbr(data, 5, 4194304, 500, 0x05);

        // Act
        var partitions = DiskDevice.ParsePartitions(data);

        // Assert
        Assert.Equal([1048576L, 3145728L], partitions.Select(static x => x.StartingOffset));
    }

    [Fact]
    public void PartitionCountIsLimitedToBuffer()
    {
        // Arrange
        var data = CreateLayout(1, 100, 1);
        WriteGpt(data, 0, 1048576, 1000, BasicData);

        // Act
        var partitions = DiskDevice.ParsePartitions(data);

        // Assert
        Assert.Single(partitions);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(47)]
    public void ShortLayoutHasNoPartition(int length) =>
        Assert.Empty(DiskDevice.ParsePartitions(new byte[length]));

    private static byte[] CreateLayout(uint style, uint count, int capacity)
    {
        var data = new byte[PartitionHeaderSize + (PartitionSize * capacity)];
        BinaryPrimitives.WriteUInt32LittleEndian(data, style);
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(4), count);
        return data;
    }

    private static void WriteGpt(byte[] data, int index, long offset, long length, Guid type)
    {
        WriteEntry(data, index, 1, offset, length);
        type.TryWriteBytes(data.AsSpan(PartitionHeaderSize + (PartitionSize * index) + 32));
    }

    private static void WriteMbr(byte[] data, int index, long offset, long length, byte type)
    {
        WriteEntry(data, index, 0, offset, length);
        data[PartitionHeaderSize + (PartitionSize * index) + 32] = type;
    }

    private static void WriteEntry(byte[] data, int index, uint style, long offset, long length)
    {
        var entry = data.AsSpan(PartitionHeaderSize + (PartitionSize * index), PartitionSize);
        BinaryPrimitives.WriteUInt32LittleEndian(entry, style);
        BinaryPrimitives.WriteInt64LittleEndian(entry[8..], offset);
        BinaryPrimitives.WriteInt64LittleEndian(entry[16..], length);
    }

    //--------------------------------------------------------------------------------
    // Volume
    //--------------------------------------------------------------------------------

    [Fact]
    public void AllExtentsAreRead()
    {
        // Arrange
        var data = new byte[8 + (24 * 2)];
        BinaryPrimitives.WriteUInt32LittleEndian(data, 2);
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(8), 1);
        BinaryPrimitives.WriteInt64LittleEndian(data.AsSpan(16), 1048576);
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(32), 3);
        BinaryPrimitives.WriteInt64LittleEndian(data.AsSpan(40), 2097152);

        // Act
        var extents = DiskDevice.ParseExtents(data);

        // Assert
        Assert.Equal([(1u, 1048576L), (3u, 2097152L)], extents.Select(static x => (x.DiskNumber, x.StartingOffset)));
    }

    [Theory]
    [InlineData(1u, 1000L, true)]
    [InlineData(1u, 1999L, true)]
    [InlineData(1u, 999L, false)]
    [InlineData(1u, 2000L, false)]
    [InlineData(0u, 1000L, false)]
    [InlineData(0xFFFFFFFFu, 1000L, false)]
    public void VolumeIsMatchedByDiskAndOffset(uint disk, long offset, bool expected)
    {
        // Arrange
        var partition = new PARTITION_INFORMATION_EX { StartingOffset = 1000, PartitionLength = 1000 };
        var extent = new DISK_EXTENT { DiskNumber = disk, StartingOffset = offset };

        // Act & Assert
        Assert.Equal(expected, DiskDevice.Contains(1, partition, extent));
    }
}
