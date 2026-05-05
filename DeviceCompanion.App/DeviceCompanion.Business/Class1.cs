namespace DeviceCompanion.Business;

public static class AuthService
{
    public static bool ValidateLogin(string username, string password)
    {
        return !string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password);
    }
}

public static class NutritionService
{
    private const int TargetProtein = 120;

    public static int GetRemainingProtein(int consumed)
    {
        if (consumed >= TargetProtein) return 0;
        return TargetProtein - consumed;
    }
}

