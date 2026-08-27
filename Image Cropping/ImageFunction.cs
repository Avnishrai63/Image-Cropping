using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

namespace Image_Cropping
{
    public static class ImageFunction
    {
        //-------------------------------------------------------
        public static Image Crop(Image image, Rectangle selection)
        {
            Bitmap bmp = (Bitmap)image;
            int frameCount = bmp.GetFrameCount(FrameDimension.Page);
            // Check if it is a bitmap:
            if (bmp == null)
                throw new ArgumentException("Error in loading image.");
            Bitmap cropBmp = null;
            // Crop the image:
            //if (selection.X == 0 && selection.Y == 0)
            //{
            //    bmp.SelectActiveFrame(FrameDimension.Page, 1);
            //    cropBmp = bmp.Clone(selection, bmp.PixelFormat);
            //}
            //else
            //{
                cropBmp = bmp.Clone(selection, bmp.PixelFormat);
            //}
            
            // Release the resources:
            image.Dispose();

            return cropBmp;
        }
        //-------------------------------------------------------

        static Boolean _editDim;
        public static Boolean EditDim
        {
            get { return ImageFunction._editDim; }
            set { ImageFunction._editDim = value; }
        }

        private static String[,] _imageDim;
        public static String[,] ImageDim
        {
            get { return ImageFunction._imageDim; }
            set { ImageFunction._imageDim = value; }
        }

        static Boolean _zoomOn;
        public static Boolean ZoomOn
        {
            get { return ImageFunction._zoomOn; }
            set { ImageFunction._zoomOn = value; }
        }

        static Boolean _imgUp;
        public static Boolean ImgUp
        {
            get { return ImageFunction._imgUp; }
            set { ImageFunction._imgUp = value; }
        }

        static Boolean _imgResize;
        public static Boolean ImgResize
        {
            get { return ImageFunction._imgResize; }
            set { ImageFunction._imgResize = value; }
        }

        //-------------------------------------------------------
        static Boolean _imgMove;
        public static Boolean ImgMove
        {
            get { return ImageFunction._imgMove; }
            set { ImageFunction._imgMove = value; }
        }

        static String lineColor;
        public static String LineColor
        {
            get { return ImageFunction.lineColor; }
            set { ImageFunction.lineColor = value; }
        }

    }
}
