namespace FileManager.Domain.Entities;

public static class FileStates
{
    public const int Received = 0, Processing = 1, Processed = 2, Failed = 3;
}

public static class JobStates
{
    public const int Pending = 0, Running = 1, Completed = 2, Failed = 3;
}

public static class JobTypes
{
    public const string CalculateSha256 = "CalculateSha256";
}