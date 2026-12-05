// CS-CAN-099: demonstrates the explicit LangVersion preview setting with valid C# 14 syntax.
namespace Catalog.Packages.LangPreview;

public class PreviewFeature
{
    // C# 14 field keyword: accesses the compiler-generated backing field.
    public string Name
    {
        get => field;
        set => field = value;
    } = "preview";

    // Collection expression also latest but included to show richer surface in preview context.
    public static int[] Numbers => [4, 5, 6];

    public string Describe() => $"{Name}:{string.Join(",", Numbers)}";

    public const string LanguageVersion = "preview";
    public const string SdkVersion = "10.0.404";
}
