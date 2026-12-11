using System.Windows.Markup;

namespace ProcX.App.Localization;

/// <summary>
/// XAML markup extension that yields a localized string, e.g. <c>Text="{loc:Loc Settings}"</c>.
/// </summary>
[MarkupExtensionReturnType(typeof(string))]
public sealed class LocExtension : MarkupExtension
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LocExtension"/> class.
    /// </summary>
    /// <param name="key">The resource key.</param>
    public LocExtension(string key) => Key = key;

    /// <summary>
    /// Gets the resource key.
    /// </summary>
    [ConstructorArgument("key")]
    public string Key { get; }

    /// <inheritdoc />
    public override object ProvideValue(IServiceProvider serviceProvider) => Loc.Get(Key);
}
