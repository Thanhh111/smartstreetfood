using SmartFoodStreet.Mobile.Helpers;
using SmartFoodStreet.Mobile.Models;
using SmartFoodStreet.Mobile.Services;
using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;

namespace SmartFoodStreet.Mobile.Views;

public partial class QrScannerPage : ContentPage
{
    private readonly PoiRepository _poiRepository;
    private readonly SpeechService _speechService = new();
    private readonly PlaybackHistoryRepository _historyRepository;

    private bool _isHandlingResult = false;

    public QrScannerPage(
        PlaybackHistoryRepository historyRepository,
        PoiRepository poiRepository)
    {
        InitializeComponent();

        _historyRepository = historyRepository;
        _poiRepository = poiRepository;

        cameraBarcodeReaderView.Options = new BarcodeReaderOptions
        {
            Formats = BarcodeFormats.TwoDimensional,
            AutoRotate = true,
            Multiple = false
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var granted = await PermissionHelper.EnsureCameraPermissionAsync();
        if (!granted)
        {
            await DisplayAlert("Thông báo", "Ứng dụng chưa được cấp quyền camera.", "OK");
            await Navigation.PopAsync();
            return;
        }

        _isHandlingResult = false;

    }

    private void BarcodesDetected(object sender, BarcodeDetectionEventArgs e)
    {
        if (_isHandlingResult)
            return;

        var result = e.Results?.FirstOrDefault();
        if (result == null)
            return;

        _isHandlingResult = true;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await HandleQrResultAsync(result.Value);
        });
    }

    private async Task HandleQrResultAsync(string qrValue)
    {
        var poiEntities = await _poiRepository.GetAllAsync();

        var poi = poiEntities
            .Where(x => x.IsActive)
            .Select(x => new PoiModel
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Address = x.Address,
                Latitude = x.Latitude,
                Longitude = x.Longitude,
                RadiusMeters = x.RadiusMeters,
                TtsScript = x.TtsScript,
                QrCodeValue = x.QrCodeValue
            })
            .FirstOrDefault(x => x.QrCodeValue == qrValue);

        if (poi == null)
        {
            await DisplayAlert("QR không hợp lệ", $"Không tìm thấy quán ứng với mã: {qrValue}", "OK");
            _isHandlingResult = false;
            return;
        }

        await DisplayAlert(
            "Đã tìm thấy quán",
            $"Tên quán: {poi.Name}\nĐịa chỉ: {poi.Address}\nMô tả: {poi.Description}",
            "OK");

        await _speechService.SpeakAsync(poi.TtsScript ?? poi.Name);
        await _historyRepository.SaveAsync(poi.Id, "QR");

        await Navigation.PopAsync();
    }
}