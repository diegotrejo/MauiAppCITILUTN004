using CommunityToolkit.Maui.Extensions;

namespace MauiAppCITILUTN004;

public partial class AvisoPopup : ContentView
{
	private Page _page;

	public AvisoPopup(Page pagina)
	{
		InitializeComponent();
		_page = pagina;
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
		await _page.ClosePopupAsync(CancellationToken.None);
    }
}