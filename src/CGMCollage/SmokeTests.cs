namespace CGMCollage;
using System.IO;
using SkiaSharp;
public static class SmokeTests
{
 static void CheckPortrait(string dir)
 {
  var file=Path.Combine(dir,"camera.jpg");
  using(var source=new SKBitmap(96,54))
  {
   using var canvas=new SKCanvas(source);
   canvas.Clear(SKColors.Blue);
   using var red=new SKPaint{Color=SKColors.Red};
   canvas.DrawRect(0,0,48,54,red);
   using var jpeg=source.Encode(SKEncodedImageFormat.Jpeg,95);
   // APP1 EXIF orientation 6 (90 degrees clockwise), immediately after the JPEG signature.
   byte[] exif=Convert.FromHexString("FFE1002245786966000049492A0008000000010012010300010000000600000000000000");
   File.WriteAllBytes(file,[0xff,0xd8,..exif,..jpeg.ToArray().Skip(2)]);
  }
  var p=new Project();
  p.SetPanelCount(1);
  p.SetCanvasSize(1080,1920);
  p.Frames[0].Image=ProjectIO.ReadImage(file);
  var project=Path.Combine(dir,"portrait.cgmcollage");
  ProjectIO.Save(project,p);
  var loaded=ProjectIO.Load(project);
  foreach(var ext in new[]{"png","jpg","webp"})
  {
   var output=Path.Combine(dir,$"portrait.{ext}");
   Renderer.Export(loaded,output);
   using var result=SKBitmap.Decode(output);
   if(result.Width!=1080||result.Height!=1920||result.GetPixel(540,240).Red<220||result.GetPixel(540,1680).Blue<220)
    throw new Exception($"Incorrect portrait size or orientation in {ext}");
  }
  loaded.SetPanelCount(3);
  loaded.ApplyTemplate("Diagonal Up");
  loaded.Frames[2].Image=loaded.Frames[0].Image;
  ProjectIO.Save(project,loaded);
  var diagonal=ProjectIO.Load(project);
  var path=Path.Combine(dir,"diagonal.png");
  Renderer.Export(diagonal,path);
  using var bitmap=SKBitmap.Decode(path);
  if(diagonal.Template!="Diagonal Up"||bitmap.GetPixel(80,640).Blue<200||bitmap.GetPixel(1000,640).Blue>150)
   throw new Exception("Diagonal portrait export lost its slanted edge");
 }
 static void CheckMagazine(string dir)
 {
  var p=new Project();
  p.ApplyTemplate("Magazine Trio");
  var photo=ProjectIO.ReadImage(Path.Combine(dir,"camera.jpg"));
  foreach(var panel in p.Frames)panel.Image=photo;
  foreach(var (width,height) in new[]{(2340,3240),(2700,3600)})
  {
   p.SetCanvasSize(width,height);
   var file=Path.Combine(dir,$"magazine-{width}.cgmcollage");
   ProjectIO.Save(file,p);
   var loaded=ProjectIO.Load(file);
   if(loaded.Template!="Magazine Trio"||loaded.Frames.Count!=3||loaded.Frames.Any(f=>f.Image is null))
    throw new Exception("Magazine project lost its layout or images");
   var output=Path.ChangeExtension(file,".png");
   Renderer.Export(loaded,output);
   using var image=SKBitmap.Decode(output);
   if(image.Width!=width||image.Height!=height)throw new Exception("Magazine export dimensions");
  }
 }
 public static int Run(string[] args){try{CollageTests.Run();if(Templates.Names.Length!=19)throw new Exception("Template count");foreach(var n in Templates.Names)if(Templates.Create(n).Count<2)throw new Exception(n);var p=new Project{Gap=12};var targeted=PanelPlacement.Plan(p,2,1);if(targeted.Count!=1||targeted[0]!=2)throw new Exception("Drop target was not preserved");using(var b=new SKBitmap(96,64)){using var c=new SKCanvas(b);c.Clear(new SKColor(236,31,83));using var paint=new SKPaint{Color=new SKColor(37,101,211)};c.DrawCircle(48,32,24,paint);using var image=SKImage.FromBitmap(b);using var data=image.Encode(SKEncodedImageFormat.Png,100);p.Frames[0].Image=new("smoke.png","image/png",Convert.ToBase64String(data.ToArray()));}p.Frames[0].Brightness=.12;p.Frames[0].Contrast=1.15;p.Frames[0].BorderWidth=4;var dir=args.SkipWhile(x=>x!="--smoke-test").Skip(1).FirstOrDefault()??Path.GetTempPath();Directory.CreateDirectory(dir);CheckPortrait(dir);CheckMagazine(dir);var project=Path.Combine(dir,"smoke.cgmcollage");ProjectIO.Save(project,p);var loaded=ProjectIO.Load(project);foreach(var ext in new[]{"png","jpg","webp"}){var output=Path.Combine(dir,$"smoke.{ext}");Renderer.Export(loaded,output);if(new FileInfo(output).Length<1000)throw new Exception($"{ext} export too small");}File.WriteAllText(Path.Combine(dir,"smoke-passed.txt"),"CGM Collage smoke test passed");return 0;}catch(Exception e){File.WriteAllText(Path.Combine(Path.GetTempPath(),"cgm-smoke-failed.txt"),e.ToString());return 1;}}
}
