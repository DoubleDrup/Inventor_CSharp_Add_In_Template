using System.Drawing;
using System.Runtime.InteropServices;

namespace MyInventorAddin.Views.RibbonView.Button.Icon;

public static class PictureDispConverter
{
	//IPictureDisp guid
	private static Guid _iPictureDispGuid = typeof(stdole.IPictureDisp).GUID;

	/// Converts an Icon into a IPictureDisp
	public static stdole.IPictureDisp ToIPictureDisp(System.Drawing.Icon icon)
	{
		var pictIcon = new PictureDescriptor.Icon(icon);
		return NativeMethods.OleCreatePictureIndirect(pictIcon, ref _iPictureDispGuid, true);
	}

	/// Converts an image into a IPictureDisp
	public static stdole.IPictureDisp ToIPictureDisp(Image image)
	{
		var bitmap = image as Bitmap ?? new Bitmap(image);

		var pictBit = new PictureDescriptor.Bitmap(bitmap);
		return NativeMethods.OleCreatePictureIndirect(pictBit, ref _iPictureDispGuid, true);
	}

	private static class NativeMethods
	{
		#pragma warning disable CS0618 // 'UnmanagedType.AsAny' is obsolete
		[DllImport("OleAut32.dll", EntryPoint = "OleCreatePictureIndirect", ExactSpelling = true, PreserveSig = false)]
		public static extern stdole.IPictureDisp OleCreatePictureIndirect([MarshalAs(UnmanagedType.AsAny)] object picdesc, ref Guid iid, [MarshalAs(UnmanagedType.Bool)] bool fOwn);
		#pragma warning restore CS0618 // 'UnmanagedType.AsAny' is obsolete
	}

	// WINFORMS COMMENT:
	// PictureDescriptor is a union in native, so we'll just
	// define different ones for the different types
	// the "unused" fields are there to make it the right
	// size, since the struct in native is as big as the biggest
	// union.

	private enum PictureTypes : int
	{
		Uninitialized = -1,
		None = 0,
		Bitmap = 1,
		Metafile = 2,
		Icon = 3,
		Enhmetafile = 4
	}

	private static class PictureDescriptor
	{
		//Icon Types

		[StructLayout(LayoutKind.Sequential)]
		public class Icon
		{
			internal int cbSizeOfStruct = Marshal.SizeOf(typeof(PictureDescriptor.Icon));
			internal int picType = (int)PictureTypes.Icon;
			internal IntPtr hicon = IntPtr.Zero;
			internal int unused1;
			internal int unused2;

			[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Security",
				"CA2122:DoNotIndirectlyExposeMethodsWithLinkDemands")]
			internal Icon(System.Drawing.Icon icon)
			{
				this.hicon = icon.ToBitmap().GetHicon();
			}
		}

		[StructLayout(LayoutKind.Sequential)]
		public class Bitmap
		{
			internal int cbSizeOfStruct = Marshal.SizeOf(typeof(PictureDescriptor.Bitmap));
			internal int picType = (int)PictureTypes.Bitmap;
			internal IntPtr hbitmap = IntPtr.Zero;
			internal IntPtr hpal = IntPtr.Zero;
			internal int unused;

			[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Security",
				"CA2122:DoNotIndirectlyExposeMethodsWithLinkDemands")]
			internal Bitmap(System.Drawing.Bitmap bitmap)
			{
				this.hbitmap = bitmap.GetHbitmap();
			}
		}
	}
}