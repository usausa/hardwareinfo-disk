namespace HardwareInfo.Disk;

using System.Runtime.InteropServices;

using Microsoft.Win32.SafeHandles;

// ReSharper disable CommentTypo
// ReSharper disable IdentifierTypo
// ReSharper disable InconsistentNaming
internal static partial class NativeMethods
{
    //------------------------------------------------------------------------
    // Const
    //------------------------------------------------------------------------

    public const int READ_ATTRIBUTE_BUFFER_SIZE = 512;
    public const int READ_THRESHOLD_BUFFER_SIZE = 512;

    public const int ERROR_ACCESS_DENIED = 5;
    public const int ERROR_INSUFFICIENT_BUFFER = 122;
    public const int ERROR_MORE_DATA = 234;
    public const int ERROR_IO_DEVICE = 1117;

    public const uint CR_SUCCESS = 0x00;
    public const uint CR_BUFFER_SMALL = 0x1A;
    public const uint DN_HAS_PROBLEM = 0x00000400;
    public const uint DEVPROP_TYPE_STRING = 0x12;

    public const uint IOCTL_SCSI_PASS_THROUGH = 0x04d004;
    public const uint IOCTL_DISK_GET_DRIVE_LAYOUT_EX = 0x070050;
    public const uint IOCTL_DISK_GET_DRIVE_GEOMETRY_EX = 0x0700A0;
    public const uint IOCTL_STORAGE_GET_DEVICE_NUMBER = 0x2D1080;
    public const uint IOCTL_STORAGE_PREDICT_FAILURE = 0x2D1100;
    public const uint IOCTL_STORAGE_QUERY_PROPERTY = 0x2D1400;
    public const uint IOCTL_VOLUME_GET_VOLUME_DISK_EXTENTS = 0x560000;

    public const uint DFP_SEND_DRIVE_COMMAND = 0x0007c084;
    public const uint DFP_RECEIVE_DRIVE_DATA = 0x0007c088;

    public const byte SMART_LBA_HI = 0xC2;
    public const byte SMART_LBA_MID = 0x4F;
    public const byte SMART_LBA_HI_EXCEEDED = 0x2C;
    public const byte SMART_LBA_MID_EXCEEDED = 0xF4;

    public const byte SCSI_IOCTL_DATA_IN = 1;
    public const byte SCSI_IOCTL_DATA_UNSPECIFIED = 2;

    public const byte READ_ATTRIBUTES = 0xD0;
    public const byte READ_THRESHOLDS = 0xD1;
    public const byte RETURN_SMART_STATUS = 0xDA;

    public const byte SMART_CMD = 0xB0;

    public const byte PARTITION_ENTRY_UNUSED = 0x00;
    public const byte PARTITION_EXTENDED = 0x05;
    public const byte PARTITION_XINT13_EXTENDED = 0x0F;

    public static readonly Guid PARTITION_MSFT_RESERVED_GUID = new("e3c9e316-0b5c-4db8-817d-f92df00215ae");

    public static readonly Guid GUID_DEVINTERFACE_DISK = new("53f56307-b6bf-11d0-94f2-00a0c91efb8b");

    public static readonly DEVPROPKEY DEVPKEY_Device_InstanceId = new(new Guid("78c34fc8-104a-4aca-9ea4-524d52996e57"), 256);
    public static readonly DEVPROPKEY DEVPKEY_Device_FriendlyName = new(new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"), 14);

    //------------------------------------------------------------------------
    // Enum
    //------------------------------------------------------------------------

    public enum STORAGE_PROPERTY_ID
    {
        StorageDeviceProperty = 0,
        StorageAdapterProperty,
        StorageDeviceIdProperty,
        StorageDeviceUniqueIdProperty,
        StorageDeviceWriteCacheProperty,
        StorageMiniportProperty,
        StorageAccessAlignmentProperty,
        StorageDeviceSeekPenaltyProperty,
        StorageDeviceTrimProperty,
        StorageDeviceWriteAggregationProperty,
        StorageDeviceDeviceTelemetryProperty,
        StorageDeviceLBProvisioningProperty,
        StorageDevicePowerProperty,
        StorageDeviceCopyOffloadProperty,
        StorageDeviceResiliencyProperty,
        StorageDeviceMediumProductType,
        StorageAdapterRpmbProperty,
        StorageDeviceIoCapabilityProperty = 48,
        StorageAdapterProtocolSpecificProperty,
        StorageDeviceProtocolSpecificProperty,
        StorageAdapterTemperatureProperty,
        StorageDeviceTemperatureProperty,
        StorageAdapterPhysicalTopologyProperty,
        StorageDevicePhysicalTopologyProperty,
        StorageDeviceAttributesProperty,
        StorageDeviceManagementStatus,
        StorageAdapterSerialNumberProperty,
        StorageDeviceLocationProperty,
        StorageDeviceNumaProperty,
        StorageDeviceZonedDeviceProperty,
        StorageDeviceUnsafeShutdownCount,
        StorageDeviceEnduranceProperty,
        StorageDeviceLedStateProperty,
        StorageDeviceSelfEncryptionProperty = 64,
        StorageFruIdProperty,
        StorageStackProperty,
        StorageAdapterProtocolSpecificPropertyEx,
        StorageDeviceProtocolSpecificPropertyEx
    }

    public enum STORAGE_QUERY_TYPE
    {
        PropertyStandardQuery = 0,
        PropertyExistsQuery,
        PropertyMaskQuery,
        PropertyQueryMaxDefined
    }

    public enum STORAGE_BUS_TYPE
    {
        BusTypeUnknown = 0x00,
        BusTypeScsi,
        BusTypeAtapi,
        BusTypeAta,
        BusType1394,
        BusTypeSsa,
        BusTypeFibre,
        BusTypeUsb,
        BusTypeRAID,
        BusTypeiScsi,
        BusTypeSas,
        BusTypeSata,
        BusTypeSd,
        BusTypeMmc,
        BusTypeVirtual,
        BusTypeFileBackedVirtual,
        BusTypeSpaces,
        BusTypeNvme,
        BusTypeSCM,
        BusTypeMax,
        BusTypeMaxReserved = 0x7F
    }

    public enum STORAGE_PROTOCOL_TYPE
    {
        ProtocolTypeUnknown = 0x00,
        ProtocolTypeScsi,
        ProtocolTypeAta,
        ProtocolTypeNvme,
        ProtocolTypeSd,
        ProtocolTypeProprietary = 0x7E,
        ProtocolTypeMaxReserved = 0x7F
    }

    public enum STORAGE_PROTOCOL_NVME_DATA_TYPE
    {
        NVMeDataTypeUnknown = 0,
        NVMeDataTypeIdentify,
        NVMeDataTypeLogPage,
        NVMeDataTypeFeature
    }

    public enum NVME_LOG_PAGES
    {
        NVME_LOG_PAGE_ERROR_INFO = 0x01,
        NVME_LOG_PAGE_HEALTH_INFO = 0x02,
        NVME_LOG_PAGE_FIRMWARE_SLOT_INFO = 0x03,
        NVME_LOG_PAGE_CHANGED_NAMESPACE_LIST = 0x04,
        NVME_LOG_PAGE_COMMAND_EFFECTS = 0x05,
        NVME_LOG_PAGE_DEVICE_SELF_TEST = 0x06,
        NVME_LOG_PAGE_TELEMETRY_HOST_INITIATED = 0x07,
        NVME_LOG_PAGE_TELEMETRY_CTLR_INITIATED = 0x08,
        NVME_LOG_PAGE_RESERVATION_NOTIFICATION = 0x80,
        NVME_LOG_PAGE_SANITIZE_STATUS = 0x81
    }

    public enum SMART_FEATURES : byte
    {
        SMART_READ_DATA = 0xD0,
        READ_THRESHOLDS = 0xD1,
        ENABLE_DISABLE_AUTOSAVE = 0xD2,
        SAVE_ATTRIBUTE_VALUES = 0xD3,
        EXECUTE_OFFLINE_DIAGS = 0xD4,
        SMART_READ_LOG = 0xD5,
        SMART_WRITE_LOG = 0xD6,
        WRITE_THRESHOLDS = 0xD7,
        ENABLE_SMART = 0xD8,
        DISABLE_SMART = 0xD9,
        RETURN_SMART_STATUS = 0xDA,
        ENABLE_DISABLE_AUTO_OFFLINE = 0xDB /* obsolete */
    }

    public enum ATA_COMMAND : byte
    {
        ATA_SMART = 0xB0,
        ATA_IDENTIFY_DEVICE = 0xEC
    }

    public enum PARTITION_STYLE
    {
        PartitionStyleMbr = 0,
        PartitionStyleGpt,
        PartitionStyleRaw
    }

    //------------------------------------------------------------------------
    // Struct
    //------------------------------------------------------------------------

    [StructLayout(LayoutKind.Sequential)]
    public readonly struct DEVPROPKEY(Guid formatId, uint propertyId)
    {
        public readonly Guid FormatId = formatId;
        public readonly uint PropertyId = propertyId;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct STORAGE_DEVICE_NUMBER
    {
        public uint DeviceType;
        public uint DeviceNumber;
        public uint PartitionNumber;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct STORAGE_PREDICT_FAILURE
    {
        public uint PredictFailure;
        public fixed byte VendorSpecific[512];
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct DISK_GEOMETRY_EX
    {
        public long Cylinders;
        public uint MediaType;
        public uint TracksPerCylinder;
        public uint SectorsPerTrack;
        public uint BytesPerSector;
        public long DiskSize;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct DRIVE_LAYOUT_INFORMATION_EX
    {
        public PARTITION_STYLE PartitionStyle;
        public uint PartitionCount;
        public fixed long Layout[5];
    }

    [StructLayout(LayoutKind.Explicit, Size = 144)]
    public struct PARTITION_INFORMATION_EX
    {
        [FieldOffset(0)]
        public PARTITION_STYLE PartitionStyle;
        [FieldOffset(8)]
        public long StartingOffset;
        [FieldOffset(16)]
        public long PartitionLength;
        [FieldOffset(24)]
        public uint PartitionNumber;
        [FieldOffset(32)]
        public byte MbrPartitionType;
        [FieldOffset(32)]
        public Guid GptPartitionType;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct VOLUME_DISK_EXTENTS
    {
        public uint NumberOfDiskExtents;
        public uint Padding;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct DISK_EXTENT
    {
        public uint DiskNumber;
        public long StartingOffset;
        public long ExtentLength;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct STORAGE_PROPERTY_QUERY
    {
        public STORAGE_PROPERTY_ID PropertyId;
        public STORAGE_QUERY_TYPE QueryType;
        public fixed byte AdditionalParameters[1];
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct STORAGE_DEVICE_DESCRIPTOR_HEADER
    {
        public uint Version;
        public uint Size;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct STORAGE_DEVICE_DESCRIPTOR
    {
        public uint Version;
        public uint Size;
        public byte DeviceType;
        public byte DeviceTypeModifier;
        [MarshalAs(UnmanagedType.U1)]
        public bool RemovableMedia;
        [MarshalAs(UnmanagedType.U1)]
        public bool CommandQueueing;
        public uint VendorIdOffset;
        public uint ProductIdOffset;
        public uint ProductRevisionOffset;
        public uint SerialNumberOffset;
        public STORAGE_BUS_TYPE BusType;
        public uint RawPropertiesLength;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct STORAGE_ACCESS_ALIGNMENT_DESCRIPTOR
    {
        public uint Version;
        public uint Size;
        public uint BytesPerCacheLine;
        public uint BytesOffsetForCacheAlignment;
        public uint BytesPerLogicalSector;
        public uint BytesPerPhysicalSector;
        public uint BytesOffsetForSectorAlignment;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct STORAGE_PROTOCOL_SPECIFIC_DATA
    {
        public STORAGE_PROTOCOL_TYPE ProtocolType;
        public uint DataType;
        public uint ProtocolDataRequestValue;
        public uint ProtocolDataRequestSubValue;
        public uint ProtocolDataOffset;
        public uint ProtocolDataLength;
        public uint FixedProtocolReturnData;
        public uint ProtocolDataRequestSubValue2;
        public uint ProtocolDataRequestSubValue3;
        public uint Reserved;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct STORAGE_QUERY_BUFFER
    {
        public STORAGE_PROPERTY_ID PropertyId;
        public STORAGE_QUERY_TYPE QueryType;
        public STORAGE_PROTOCOL_SPECIFIC_DATA ProtocolSpecific;
        public fixed byte Buffer[512];
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct NVME_HEALTH_INFO_LOG
    {
        public byte CriticalWarning;
        public fixed byte CompositeTemp[2];
        public byte AvailableSpare;
        public byte AvailableSpareThreshold;
        public byte PercentageUsed;
        public fixed byte Reserved1[26];
        public fixed byte DataUnitRead[16];
        public fixed byte DataUnitWritten[16];
        public fixed byte HostReadCommands[16];
        public fixed byte HostWriteCommands[16];
        public fixed byte ControllerBusyTime[16];
        public fixed byte PowerCycles[16];
        public fixed byte PowerOnHours[16];
        public fixed byte UnsafeShutdowns[16];
        public fixed byte MediaAndDataIntegrityErrors[16];
        public fixed byte NumberErrorInformationLogEntries[16];
        public uint WarningCompositeTemperatureTime;
        public uint CriticalCompositeTemperatureTime;
        public fixed ushort TemperatureSensor[8];
        public fixed byte Reserved2[296];
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct IDEREGS
    {
        public SMART_FEATURES FeaturesReg;
        public byte SectorCountReg;
        public byte SectorNumberReg;
        public byte CylLowReg;
        public byte CylHighReg;
        public byte DriveHeadReg;
        public ATA_COMMAND CommandReg;
        public byte Reserved;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct SENDCMDINPARAMS
    {
        public uint BufferSize;
        public IDEREGS DriveRegs;
        public byte DriveNumber;
        public fixed byte Reserved[3];
        public fixed uint wReserved[4];
        public fixed byte Buffer[1];
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct DRIVERSTATUS
    {
        public byte DriverError;
        public byte IDEError;
        public fixed byte Reserved[10];
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct STATUSCMDOUTPARAMS
    {
        public uint BufferSize;
        public DRIVERSTATUS DriverStatus;
        public IDEREGS DriveRegs;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct SMART_ATTRIBUTE
    {
        public byte Id;
        public short Flags;
        public byte CurrentValue;
        public byte WorstValue;
        public fixed byte RawValue[6];
        public byte Reserved;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct SMART_THRESHOLD
    {
        public byte Id;
        public byte Threshold;
        public fixed byte Reserved[10];
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct ATTRIBUTECMDOUTPARAMS
    {
        public uint BufferSize;
        public DRIVERSTATUS DriverStatus;
        public byte Version;
        public byte Reserved;
        public fixed byte Attributes[READ_ATTRIBUTE_BUFFER_SIZE - 2];
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct THRESHOLDCMDOUTPARAMS
    {
        public uint BufferSize;
        public DRIVERSTATUS DriverStatus;
        public byte Version;
        public byte Reserved;
        public fixed byte Thresholds[READ_THRESHOLD_BUFFER_SIZE - 2];
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct SCSI_PASS_THROUGH
    {
        public short Length;
        public byte ScsiStatus;
        public byte PathId;
        public byte TargetId;
        public byte Lun;
        public byte CdbLength;
        public byte SenseInfoLength;
        public byte DataIn;
        public int DataTransferLength;
        public int TimeOutValue;
        public IntPtr DataBufferOffset;
        public int SenseInfoOffset;
        public fixed byte Cdb[16];
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct SCSI_PASS_THROUGH_WITH_BUFFERS
    {
        public SCSI_PASS_THROUGH Spt;
        public fixed byte Sense[32];
        public fixed byte Data[512];
    }

    //------------------------------------------------------------------------
    // Method
    //------------------------------------------------------------------------

    private const string Kernel32 = "kernel32.dll";

    private const string CfgMgr32 = "cfgmgr32.dll";

    [LibraryImport(CfgMgr32, EntryPoint = "CM_Get_Device_Interface_List_SizeW")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static partial uint CM_Get_Device_Interface_List_Size(
        out uint length,
        in Guid interfaceClassGuid,
        IntPtr deviceId,
        uint flags);

    [LibraryImport(CfgMgr32, EntryPoint = "CM_Get_Device_Interface_ListW", StringMarshalling = StringMarshalling.Utf16)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static partial uint CM_Get_Device_Interface_List(
        in Guid interfaceClassGuid,
        IntPtr deviceId,
        Span<char> buffer,
        uint bufferLength,
        uint flags);

    [LibraryImport(CfgMgr32, EntryPoint = "CM_Get_Device_Interface_PropertyW", StringMarshalling = StringMarshalling.Utf16)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static partial uint CM_Get_Device_Interface_Property(
        string deviceInterface,
        in DEVPROPKEY propertyKey,
        out uint propertyType,
        Span<byte> propertyBuffer,
        ref uint propertyBufferSize,
        uint flags);

    [LibraryImport(CfgMgr32, EntryPoint = "CM_Locate_DevNodeW", StringMarshalling = StringMarshalling.Utf16)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static partial uint CM_Locate_DevNode(
        out uint devInst,
        string deviceId,
        uint flags);

    [LibraryImport(CfgMgr32, EntryPoint = "CM_Get_DevNode_PropertyW")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static partial uint CM_Get_DevNode_Property(
        uint devInst,
        in DEVPROPKEY propertyKey,
        out uint propertyType,
        Span<byte> propertyBuffer,
        ref uint propertyBufferSize,
        uint flags);

    [LibraryImport(CfgMgr32)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static partial uint CM_Get_DevNode_Status(
        out uint status,
        out uint problemNumber,
        uint devInst,
        uint flags);

    [LibraryImport(Kernel32, EntryPoint = "CreateFileW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    public static partial SafeFileHandle CreateFile(
        string fileName,
        FileAccess desiredAccess,
        FileShare shareMode,
        IntPtr securityAttributes,
        FileMode creationDisposition,
        FileAttributes flagsAndAttributes,
        IntPtr templateFile);

    [LibraryImport(Kernel32, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool DeviceIoControl(
        SafeHandle device,
        uint ioControlCode,
        ref STORAGE_PROPERTY_QUERY inBuffer,
        int inBufferSize,
        ref STORAGE_DEVICE_DESCRIPTOR_HEADER outBuffer,
        int outBufferSize,
        out uint bytesReturned,
        IntPtr overlapped);

    [LibraryImport(Kernel32, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool DeviceIoControl(
        SafeHandle device,
        uint ioControlCode,
        ref STORAGE_PROPERTY_QUERY inBuffer,
        int inBufferSize,
        IntPtr outBuffer,
        uint outBufferSize,
        out uint bytesReturned,
        IntPtr overlapped);

    [LibraryImport(Kernel32, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool DeviceIoControl(
        SafeHandle device,
        uint ioControlCode,
        IntPtr inBuffer,
        int inBufferSize,
        IntPtr outBuffer,
        int outBufferSize,
        out uint bytesReturned,
        IntPtr overlapped);

    [LibraryImport(Kernel32, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool DeviceIoControl(
        SafeHandle device,
        uint ioControlCode,
        ref SENDCMDINPARAMS inBuffer,
        int inBufferSize,
        ref STATUSCMDOUTPARAMS outBuffer,
        int outBufferSize,
        out uint bytesReturned,
        IntPtr overlapped);

    [LibraryImport(Kernel32, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool DeviceIoControl(
        SafeHandle device,
        uint ioControlCode,
        ref SENDCMDINPARAMS inBuffer,
        int inBufferSize,
        IntPtr lpOutBufferutBuffer,
        int outBufferSize,
        out uint bytesReturned,
        IntPtr overlapped);

    [LibraryImport(Kernel32, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool DeviceIoControl(
        SafeHandle device,
        uint ioControlCode,
        ref STORAGE_PROPERTY_QUERY inBuffer,
        int inBufferSize,
        ref STORAGE_ACCESS_ALIGNMENT_DESCRIPTOR outBuffer,
        int outBufferSize,
        out uint bytesReturned,
        IntPtr overlapped);
}
// ReSharper restore InconsistentNaming
// ReSharper restore IdentifierTypo
// ReSharper restore CommentTypo
