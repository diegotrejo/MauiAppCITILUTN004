using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;

namespace MauiAppCITILUTN004
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            //// usar toast de community toolkit
            //var context = new CancellationTokenSource();
            //var toast = Toast.Make( CounterBtn.Text, ToastDuration.Long, 14 );
            //await toast.Show(context.Token);

            // usar snackbar
            var context = new CancellationTokenSource();
            var opciones = new SnackbarOptions
            {
                BackgroundColor = Colors.DarkBlue,
                TextColor = Colors.White,
                ActionButtonTextColor = Colors.Orange,
                CornerRadius = new CornerRadius(10)
            };
            Action action = async () => await Toast.Make("Queda advertido").Show(context.Token);
            var snackbar = Snackbar.Make(
                "Esta es una advertencia, no haga click aqui"
                ,action,
                "Haga click aqui",
                TimeSpan.FromSeconds(5),
                opciones
            );

            await snackbar.Show(context.Token);

            SemanticScreenReader.Announce(CounterBtn.Text);
        }

        private async void cmdPopup_Clicked(object sender, EventArgs e)
        {
            await this.ShowPopupAsync(
                new AvisoPopup(this),
                PopupOptions.Empty,
                CancellationToken.None
            );
        }
    }
}
