namespace DotFin.Controls;

public partial class AccumulationItem : ContentView
{
	public static readonly BindableProperty TitleProperty = BindableProperty.Create(nameof(Title), typeof(string), typeof(AccumulationItem), string.Empty);

	public string Title
	{
		get => (string)GetValue(TitleProperty);
		set => SetValue(TitleProperty, value);
	}

    public AccumulationItem()
	{
		
	}
}