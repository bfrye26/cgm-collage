using SkiaSharp;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.IO;
namespace CGMCollage;
public static class ProjectIO
{
 static readonly JsonSerializerOptions Options=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase,PropertyNameCaseInsensitive=true,WriteIndented=true,DefaultIgnoreCondition=JsonIgnoreCondition.WhenWritingNull};
 public static void Save(string path,Project p){p.Format=5;p.AppVersion="3.1.2";File.WriteAllText(path,JsonSerializer.Serialize(p,Options));}
 public static Project Load(string path){var p=JsonSerializer.Deserialize<Project>(File.ReadAllText(path),Options)??throw new InvalidDataException("The project file is empty.");Normalize(p);return p;}
 static void Normalize(Project p){if(p.CanvasWidth<64)p.CanvasWidth=1200;if(p.CanvasHeight<64)p.CanvasHeight=675;if(p.Frames.Count==0)p.Frames=Templates.Create("Angled Triptych");foreach(var f in p.Frames){if(f.Zoom<=0)f.Zoom=1;if(f.Contrast<=0)f.Contrast=1;if(f.Saturation<=0)f.Saturation=1;if(f.Opacity<=0)f.Opacity=1;if(string.IsNullOrWhiteSpace(f.Shape))f.Shape="rect";if(string.IsNullOrWhiteSpace(f.FitMode))f.FitMode="fill";}}
 public static EmbeddedImage ReadImage(string path)
 {
  var bytes=File.ReadAllBytes(path);
  using var data=SKData.CreateCopy(bytes);
  using var codec=SKCodec.Create(data);
  using var bitmap=codec is null?null:SKBitmap.Decode(codec);
  if(bitmap is null)throw new InvalidDataException($"The image '{Path.GetFileName(path)}' could not be decoded. Convert it to PNG or JPEG and try again.");
  var ext=Path.GetExtension(path).ToLowerInvariant();
  var mime=ext switch{".png"=>"image/png",".webp"=>"image/webp",".gif"=>"image/gif",".bmp"=>"image/bmp",".tif" or ".tiff"=>"image/tiff",_=>"image/jpeg"};
  // Bake the camera orientation into new imports once. Existing projects retain their manual rotations.
  if(codec!.EncodedOrigin!=SKEncodedOrigin.TopLeft)
  {
   using var upright=Orient(bitmap,codec.EncodedOrigin);
   using var png=upright.Encode(SKEncodedImageFormat.Png,100);
   bytes=png.ToArray();
   mime="image/png";
  }
  return new(Path.GetFileName(path),mime,Convert.ToBase64String(bytes));
 }
 static SKBitmap Orient(SKBitmap source,SKEncodedOrigin origin)
 {
  bool swap=origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
  var result=swap?new SKBitmap(source.Height,source.Width):new SKBitmap(source.Width,source.Height);
  using var canvas=new SKCanvas(result);
  canvas.Clear(SKColors.Transparent);
  canvas.Translate(result.Width/2f,result.Height/2f);
  switch(origin)
  {
   case SKEncodedOrigin.TopRight: canvas.Scale(-1,1);break;
   case SKEncodedOrigin.BottomRight: canvas.RotateDegrees(180);break;
   case SKEncodedOrigin.BottomLeft: canvas.Scale(1,-1);break;
   case SKEncodedOrigin.LeftTop: canvas.RotateDegrees(90);canvas.Scale(1,-1);break;
   case SKEncodedOrigin.RightTop: canvas.RotateDegrees(90);break;
   case SKEncodedOrigin.RightBottom: canvas.RotateDegrees(90);canvas.Scale(-1,1);break;
   case SKEncodedOrigin.LeftBottom: canvas.RotateDegrees(-90);break;
  }
  canvas.DrawBitmap(source,-source.Width/2f,-source.Height/2f);
  return result;
 }
 public static string AutosavePath=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"CGM Collage","Recovery.cgmcollage");
}
