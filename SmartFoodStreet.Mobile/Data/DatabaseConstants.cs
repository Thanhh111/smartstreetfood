namespace SmartFoodStreet.Mobile.Data;

public static class DatabaseConstants
{
    public const string DatabaseFilename = "smartfoodstreet.db3";

    public static string DatabasePath =>
        Path.Combine(
            FileSystem.AppDataDirectory,
            DatabaseFilename);
}
