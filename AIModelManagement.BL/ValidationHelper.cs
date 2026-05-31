namespace AIModelManagement.BL;

public static class ValidationHelper
{
    public static void RequireNotEmpty(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{fieldName} boş olamaz.");
    }

    public static void RequireOneOf(string value, string fieldName, IEnumerable<string> allowed)
    {
        if (!allowed.Contains(value))
            throw new ArgumentException($"{fieldName} geçersiz: '{value}'.");
    }
}
