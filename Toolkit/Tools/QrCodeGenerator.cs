using QRCodeDecoderLibrary;
using QRCodeEncoderLibrary;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Upsilon.Common.Forms;
using Upsilon.Common.Library;
using System.ComponentModel;
using Timer = System.Windows.Forms.Timer;
using Toolkit.Properties;

namespace Upsilon.Apps.Tools.Toolkit.Tools
{
   public partial class QrCodeGenerator : UserControl, ITool
   {
      #region ITool

      private enum Arguments
      {
         lines,
         e,
         errlvl,
      }

      public Icon Icon => Resources.Icon;

      private YWindow? _window = null;
      [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
      public YWindow Window
      {
         get
         {
            if (_window == null
                || _window.IsDisposed)
            {
               _window = YWindow.FromControl(this);
            }

            return _window;
         }
         set
         {
            if (_window != value) _window = value;
         }
      }

      public YRawArgumentParser ArgumentParser { get; private set; }
      private readonly YListArgument<Arguments> _lines;
      private readonly YValueArgument<Arguments> _errorLevel;

      public void Parse(string args)
      {
         _ = ArgumentParser.Parse(args);

         _text_TB.Text = string.Join("\r\n", _lines.Values);

         _errLvl_NUD.Value = byte.Parse(_errorLevel.Value);
      }

      public string GetHelp() => ((YArgumentParser<Arguments>)ArgumentParser).GetHelp();

      #endregion

      public QrCodeGenerator()
      {
         InitializeComponent();

         Text = GetType().Name;

         YArgumentParser<Arguments> argumentParser = new(description: "Generate or read QrCodes.", addHelp: false);
         _lines = new(description: "Lines to encode.", name: Arguments.lines, arg: "LINE", defaultValues: Array.Empty<string>());
         _errorLevel = new(description: "Error level. Should be one of the following : 0, 1, 2, 3.", name: Arguments.errlvl, alias: Arguments.e, arg: "ERR", defaultValue: "3", validator: "(0|1|2|3)");

         ArgumentParser = argumentParser
             .RegisterMainArgument(_lines)
             .RegisterArgument(_errorLevel);

         Timer t = new()
         {
            Interval = 500
         };
         t.Tick += (s, e) =>
         {
            t.Stop();
            _ = _text_TB.Focus();
         };
         t.Start();

         _text_TB.TextChanged += _infoChanged;
         _errLvl_NUD.ValueChanged += _infoChanged;
         _scan_B.Click += _scan_B_Click;
         _save_B.Click += _save_B_Click;

         _infoChanged();
      }

      private void _save_B_Click(object? sender, EventArgs e)
      {
         if (_qrCode_PB.Image == null)
         {
            return;
         }

         SaveFileDialog saveFileDialog = new()
         {
            Title = "Save the QR Code as image",
            FileName = "QrCode",
            Filter = "Jpeg (*.jpg)|*.jpg" +
                 "|Bitmap (*.bmp)|*.bmp" +
                 "|Gif (*.gif)|*.gif" +
                 "|Icon (*.ico)|*.ico" +
                 "|Png (*.png)|*.png" +
                 "|All files (*.*)|*.*",
         };

         if (saveFileDialog.ShowDialog() != DialogResult.OK)
         {
            return;
         }

         ImageFormat imageFormat = Path.GetExtension(saveFileDialog.FileName) switch
         {
            ".gif" => ImageFormat.Gif,
            ".ico" => ImageFormat.Icon,
            ".jpg" => ImageFormat.Jpeg,
            ".png" => ImageFormat.Png,
            _ => ImageFormat.Bmp,
         };
         _qrCode_PB.Image.Save(saveFileDialog.FileName, imageFormat);
      }

      private void _scan_B_Click(object? sender, EventArgs e)
      {
         _text_TB.Text = string.Empty;
         _ = Task.Run(_scanScreen);
      }

      private void _scanScreen()
      {
         _ = Task.Delay(200);

         QRDecoder qrCodeDecoder = new();

         foreach (Screen? screen in Screen.AllScreens)
         {
            Rectangle captureRectangle = screen.Bounds;
            Bitmap captureBitmap = new(captureRectangle.Width, captureRectangle.Height, PixelFormat.Format32bppArgb);

            Graphics captureGraphics = Graphics.FromImage(captureBitmap);
            captureGraphics.CopyFromScreen(captureRectangle.Left, captureRectangle.Top, 0, 0, captureRectangle.Size);

            QRCodeResult[] screenQrCodes = qrCodeDecoder.ImageDecoder(captureBitmap);

            if (screenQrCodes != null)
            {
               List<string> codes = new();

               foreach (QRCodeResult? screenQrCode in screenQrCodes)
               {
                  Decoder decoder = Encoding.UTF8.GetDecoder();
                  int CharCount = decoder.GetCharCount(screenQrCode.DataArray, 0, screenQrCode.DataArray.Length);
                  char[] CharArray = new char[CharCount];
                  _ = decoder.GetChars(screenQrCode.DataArray, 0, screenQrCode.DataArray.Length, CharArray, 0);

                  codes.Add(new(CharArray));
               }

               _ = _text_TB.Invoke(() => _text_TB.Text += string.Join("\r\n", codes));
            }
         }
      }

      private void _infoChanged(object? sender = null, EventArgs? e = null)
      {
         _text_GB.Text = $"Text length : {_text_TB.Text.Length}";

         try
         {
            _qrCode_PB.Image = _generateQrCode();
         }
         catch (Exception ex)
         {
            if (ex is YException exception)
            {
               exception.Handle();
            }

            _qrCode_PB.Image = null;

            _ = YUserInteract.Alert(ex.Message);
         }
      }

      private Bitmap? _generateQrCode()
      {
         if (_text_TB.Text.IsNullOrEmpty())
         {
            return null;
         }

         QREncoder qrGenerator = new()
         {
            ErrorCorrection = (QRCodeEncoderLibrary.ErrorCorrection)_errLvl_NUD.Value
         };
         bool[,] matrix = qrGenerator.Encode(_text_TB.Text);

         QRSaveBitmapImage qrCodeImage = new(matrix)
         {
            ModuleSize = 100,
            QuietZone = 50
         };

         MemoryStream ms = new();
         qrCodeImage.SaveQRCodeToImageFile(ms, ImageFormat.Bmp);

         return (Bitmap)Image.FromStream(ms);
      }
   }
}
