using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace Quick.Captcha.Legacy;

public class CaptchaProvider
{
    private const string CaptchaChars = "23456789abcdefghjkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ";
    private string[] CaptchaFonts = ["sans-serif", "serif"];

    private int width;
    private int height;
    private int charCount;
    private Random random;

    public Color BackgroundColor { get; set; } = Color.White;
    public ImageFormat OutputImageFormat { get; set; } = ImageFormat.Jpeg;

    public CaptchaProvider(int width = 60, int height = 30, int charCount = 4)
    {
        this.width = width;
        this.height = height;
        this.charCount = charCount;
        random = new Random();
    }

    private Color GetRandomColor_Light()
    {
        var r = random.Next(0, 255);
        var g = random.Next(255 - r, 255);
        var b = random.Next(255 - g, 255);
        return Color.FromArgb(r, g, b);
    }

    private Color GetRandomColor_Dark()
    {
        var r = random.Next(0, 255);
        var g = random.Next(0, 255 - r);
        var b = random.Next(0, 255 - g);
        return Color.FromArgb(r, g, b);
    }

    public string Generate(Stream outputStream)
    {
        Bitmap bitmap = new Bitmap(width, height);
        Graphics graphics = Graphics.FromImage(bitmap);//生成画布
        graphics.Clear(BackgroundColor);//清空画布
        string code = string.Empty;
        //生成验证码
        for (int i = 0; i < charCount; i++)
            code += CaptchaChars[random.Next(0, CaptchaChars.Length - 1)];
        //画二十条干扰线
        for (int i = 0; i < 20; i++)
        {
            int x1 = random.Next(bitmap.Width);
            int y1 = random.Next(bitmap.Height);
            int x2 = random.Next(bitmap.Width);
            int y2 = random.Next(bitmap.Height);
            graphics.DrawLine(new Pen(GetRandomColor_Dark()), x1, y1, x2, y2);
        }
        //画200个干扰点
        for (int i = 0; i < 200; i++)
        {
            int x1 = random.Next(bitmap.Width);
            int y1 = random.Next(bitmap.Height);
            bitmap.SetPixel(x1, y1, GetRandomColor_Dark());
        }
        //画边框
        graphics.DrawRectangle(new Pen(Color.Black), new Rectangle(0, 0, bitmap.Width - 1, bitmap.Height - 1));

        //填充生成的验证码

        var rectWidth = width / (charCount + 0);
        for (var i = 0; i < charCount; i++)
        {
            var c = code[i].ToString();
            var rectX = rectWidth * i;
            var fontFamily = CaptchaFonts[random.Next(0, CaptchaFonts.Length - 1)];
            var font = new Font(fontFamily, Math.Min(rectWidth, height));
            var cSize = graphics.MeasureString(c, font);
            //实例化渐变画刷
            var linearGradientBrush = new LinearGradientBrush(new Rectangle(0, 0, bitmap.Width, bitmap.Height), GetRandomColor_Light(), GetRandomColor_Dark(), Convert.ToSingle(random.Next()));

            var matrix = graphics.Transform;
            matrix.RotateAt(random.Next(-20, 20), new PointF(rectX + rectWidth / 2, height / 2));
            graphics.Transform = matrix;
            var cX = random.Next(0 - rectWidth / 4, rectWidth / 4) + rectX + (rectWidth - cSize.Width) / 2;
            if (cX < 0)
                cX = 0;
            if (cX > width - cSize.Width)
                cX = width - cSize.Width;
            var cY = random.Next(0 - height / 4, height / 4) + (height - cSize.Height) / 2;
            if (cY < 0)
                cY = 0;
            if (cY > height - cSize.Height)
                cY = height - cSize.Height;
            graphics.DrawString(c, font, linearGradientBrush, new PointF(cX, cY));
            matrix.Reset();
            graphics.Transform = matrix;
        }
        bitmap.Save(outputStream, OutputImageFormat);
        return code;
    }

    public string Generate(string outputFile)
    {
        using (var fs = File.OpenWrite(outputFile))
            return Generate(fs);
    }
}
