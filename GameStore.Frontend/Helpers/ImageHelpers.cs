using System.Text.RegularExpressions;

namespace GameStore.Frontend.Helpers;

public static class ImageHelper
{
    public static string Slug(string name)
        => Regex.Replace(name.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');

    public static string Url(string name) => $"/images/{Slug(name)}.jpg";
}