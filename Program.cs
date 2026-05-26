using SEOreMapGenerator.Models;
using SkiaSharp;
using System.Text.Json;

namespace SEOreMapGenerator
{
    internal class Program
    {
        private enum TextureSide
        {
            Up,
            Down,
            Front,
            Right,
            Back,
            Left
        }
        private static Dictionary<TextureSide, string> textureNamesDictionary = new Dictionary<TextureSide, string>
        {
            { TextureSide.Up, "up_mat.png" },
            { TextureSide.Down, "down_mat.png" },
            { TextureSide.Front, "front_mat.png" },
            { TextureSide.Right, "right_mat.png" },
            { TextureSide.Back, "back_mat.png" },
            { TextureSide.Left, "left_mat.png" }
        };
        private static GeneratorConfig? config;
        private static Random random = new Random();
        static void Main(string[] args)
        {
            InitializeConfig();

            foreach(TextureSide side in textureNamesDictionary.Keys)
            {
                GenerateImage(textureNamesDictionary[side]);
            }
        }

        private static void InitializeConfig()
        {
            string configPath = Path.Combine(AppContext.BaseDirectory, "Configs", "config.json");

            string json = File.ReadAllText(configPath);

            config = JsonSerializer.Deserialize<GeneratorConfig>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (config == null)
            {
                throw new Exception("can't read config.json");
            }
        }

        static int RandomSign()
        {
            if (random.NextDouble() > 0.5)
            {
                return 1;
            } else
            {
                return -1;
            }
        }

        static void PaintBitmapWhite(SKBitmap bitmap)
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
                for (int y = 0; y < bitmap.Height; y++)
                {
                    bitmap.SetPixel(x, y, new SKColor(0, 0, 255, 255));
                }
            }
        }

        static int KmToPixelsCeiling(double km, double planetDiameter, int imageWidthPx)
        {
            double equatorLength = Math.PI * planetDiameter;

            return (int)Math.Ceiling(km * imageWidthPx * 4 / equatorLength);
        }

        static int KmToPixelsFloor(double km, double planetDiameter, int imageWidthPx)
        {
            double equatorLength = Math.PI * planetDiameter;

            return (int)Math.Floor(km * imageWidthPx * 4 / equatorLength);
        }

        static void DrawVein(
            SKBitmap bitmap,
            int centerX,
            int centerY,
            int radius,
            byte blueChannelValue)
        {
            int minX = Math.Max(0, centerX - radius);
            int maxX = Math.Min(bitmap.Width - 1, centerX + radius);

            int minY = Math.Max(0, centerY - radius);
            int maxY = Math.Min(bitmap.Height - 1, centerY + radius);

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    if (random.NextDouble() < 0.75)
                    {
                        bitmap.SetPixel(x, y, new SKColor(0, 0, blueChannelValue, 255));
                    }
                }
            }
        }

        static int GetVeinShift(
            double minDistance,
            double maxDistance,
            double planetDiameter,
            int imageWidthPx)
        {
            return KmToPixelsFloor(
                random.NextDouble() * (maxDistance + minDistance) / 2,
                planetDiameter,
                imageWidthPx);
        }

        private static void GenerateImage(string imageName)
        {
            if (config == null)
            {
                throw new Exception("can't read config.json");
            }

            if (config.OreMappings == null)
            {
                throw new Exception("config.OreMappings is null");
            }

            var bitmap = new SKBitmap(config.OutputImageWidthPx, config.OutputImageWidthPx);

            PaintBitmapWhite(bitmap);

            for (int k = 0; k < config.OreMappings.Count; k++)
            {
                OreMapping oreMapping = config.OreMappings[k];

                int gridStep = KmToPixelsCeiling(
                    (oreMapping.MaxDistanceToNextVeinKm + oreMapping.MinDistanceToNextVeinKm) / 2,
                    config.PlanetDiameterKm,
                    config.OutputImageWidthPx);

                for (int x = 0; x < config.OutputImageWidthPx; x += gridStep)
                {
                    for (int y = 0; y < config.OutputImageWidthPx; y += gridStep)
                    {
                        int x1 = x + GetVeinShift(
                            oreMapping.MinDistanceToNextVeinKm / 2,
                            oreMapping.MaxDistanceToNextVeinKm / 2,
                            config.PlanetDiameterKm,
                            config.OutputImageWidthPx) * RandomSign();
                        int y1 = y + GetVeinShift(
                            oreMapping.MinDistanceToNextVeinKm / 2,
                            oreMapping.MaxDistanceToNextVeinKm / 2,
                            config.PlanetDiameterKm,
                            config.OutputImageWidthPx) * RandomSign();

                        if (x1 < 0 || y1 < 0 || x1 >= config.OutputImageWidthPx || y1 >= config.OutputImageWidthPx)
                        {
                            continue;
                        }

                        int veinRadius = KmToPixelsFloor(
                            oreMapping.MinVeinDiameterKm
                                + random.NextDouble()
                                * (oreMapping.MaxVeinDiameterKm - oreMapping.MinVeinDiameterKm),
                            config.PlanetDiameterKm,
                            config.OutputImageWidthPx);

                        DrawVein(bitmap, x1, y1, veinRadius, oreMapping.BlueChannelValue);
                    }
                }
            }

            // bitmap to image
            using var image = SKImage.FromBitmap(bitmap);

            // image to png
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);

            string outputDir = Path.Combine(AppContext.BaseDirectory, "Output");
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, imageName);

            //save png as file
            using var stream = File.OpenWrite(outputPath);
            data.SaveTo(stream);
            stream.Close();
        }
    }
}