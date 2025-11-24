namespace AMP.Shared;

public class EventRecordsModel
{
    public string id { get; set; }
    public Source source { get; set; }
    public List<long> sorts { get; set; }
}

public class Source
{
    public Detail Detail { get; set; } = new();
    public From From { get; set; } = new();
    public To To { get; set; } = new();
    public string Event { get; set; } = string.Empty;
    public string FromChainId { get; set; } = string.Empty;
    public string ToChainId { get; set; } = string.Empty;
    public string FromType { get; set; } = string.Empty;
    public string ToType { get; set; } = string.Empty;
    public DateTime? CollectDate { get; set; }
    public long? CollectDateUnixMS { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Trigger { get; set; } = string.Empty;
    public string Engine { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public bool? Detected { get; set; }
    public string Severity { get; set; } = string.Empty;
    public Client Client { get; set; } = new();
}

public class Detail { }

public class From
{
    public Process Process { get; set; } = new();
    public Connection Connection { get; set; } = new();
}

public class To
{
    public Process Process { get; set; } = new();
    public Connection Connection { get; set; } = new();
}

public class Client
{
    public string ComputerName { get; set; } = string.Empty;
    public string ID { get; set; } = string.Empty;
    public string IP { get; set; } = string.Empty;
    public List<string> LoggedInUsers { get; set; } = new();
    public string MAC { get; set; } = string.Empty;
    public SystemInfo System { get; set; } = new();
    public Padvish Padvish { get; set; } = new();
    public Location LocationByTimezone { get; set; } = new();
}

public class SystemInfo
{
    public OS OS { get; set; } = new();
    public string Platform { get; set; } = string.Empty;
}

public class OS
{
    public string BuildNumber { get; set; } = string.Empty;
}

public class Padvish
{
    public long DBVersion { get; set; }
    public DateTime DBDate { get; set; }
    public Group Group { get; set; } = new();
    public string LicenseType { get; set; } = string.Empty;
    public string ModelVersion { get; set; } = string.Empty;
    public ProtectionState ProtectionState { get; set; } = new();
    public string Version { get; set; } = string.Empty;
}

public class Group
{
    public int ID { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ProtectionState
{
    public bool DeviceControl { get; set; }
    public bool SystemGuard { get; set; }
}

public class Location
{
    public double lat { get; set; }
    public double lon { get; set; }
}

public class Process
{
    public int PID { get; set; }
    public string CommandLine { get; set; } = string.Empty;
    public string GUID { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public FileDetail File { get; set; } = new();
    public ParentProcess Parent { get; set; } = new();
}

public class ParentProcess
{
    public int PID { get; set; }
    public string CommandLine { get; set; } = string.Empty;
    public string GUID { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
}

public class FileDetail
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string TargetPath { get; set; } = string.Empty;
    public long Size { get; set; }
    public List<string> Attributes { get; set; } = new();
    public DateTime CreatedTime { get; set; }
    public long CreatedTimeUnixMS { get; set; }
    public DateTime ModifiedTime { get; set; }
    public long ModifiedTimeUnixMS { get; set; }
    public DateTime AccessedTime { get; set; }
    public long AccessedTimeUnixMS { get; set; }
    public string Type { get; set; } = string.Empty;
    public Hash Hash { get; set; } = new();
    public PadvishFileVersion Version { get; set; } = new();
    public List<string> DigitalSignatures { get; set; } = new();
    public Partition Partition { get; set; } = new();
}

public class Hash
{
    public string MD5 { get; set; } = string.Empty;
    public string SHA1 { get; set; } = string.Empty;
    public string SHA256 { get; set; } = string.Empty;
}

public class PadvishFileVersion
{
    public string FileVersion { get; set; } = string.Empty;
    public string FileDescription { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string InternalName { get; set; } = string.Empty;
    public Product Product { get; set; } = new();
}

public class Product
{
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
}

public class Partition
{
    public string ID { get; set; } = string.Empty;
    public long Size { get; set; }
    public string Type { get; set; } = string.Empty;
    public Disk Disk { get; set; } = new();
}

public class Disk
{
    public string ID { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class Connection
{
    public string IPProtocol { get; set; } = string.Empty;
    public string AppProtocol { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public Endpoint Src { get; set; } = new();
    public Endpoint Dst { get; set; } = new();
}

public class Endpoint
{
    public string IP { get; set; } = string.Empty;
    public int Port { get; set; }
}
