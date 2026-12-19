//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Reflection;
using System.Drawing;
using SkiaSharp;

namespace Cliver.PdfDocumentParser
{
    public abstract class BitmapPreprocessor
    {
        //public abstract void GetProcessed(ref Bitmap bitmap);
        public abstract void GetProcessed(ref SKBitmap bitmap);

        public static Type CompileBitmapPreprocessorType(string bitmapPreprocessorClassDefinition)
        {
            Type t = Compiler.FindSubTypes(typeof(BitmapPreprocessor), Compiler.Compile(bitmapPreprocessorClassDefinition, Assembly.GetExecutingAssembly())).FirstOrDefault();
            if (t == null)
                throw new Exception("No sub-type of '" + typeof(BitmapPreprocessor).Name + "' was found in the hot-compiled type definition.");
            return t;
        }

        public static BitmapPreprocessor CreateBitmapPreprocessor(Template template)
        {
            Log.Inform("Compiling '" + template.Name + "' DocumentParser...");
            Type bitmapPreprocessorType = CompileBitmapPreprocessorType(template.BitmapPreprocessorClassDefinition);
            //object obj = Activator.CreateInstance(type);
            //var f =  type.InvokeMember("test",
            //      BindingFlags.Default | BindingFlags.InvokeMethod,
            //      null,
            //      obj,
            //      new object[] { "test" });
            return (BitmapPreprocessor)Activator.CreateInstance(bitmapPreprocessorType);
        }
    }
}