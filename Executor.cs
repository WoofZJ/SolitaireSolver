using System.Runtime.InteropServices;
using OpenCvSharp;

namespace SolitaireSolver;

public static class Executor
{
    [DllImport("user32.dll")]
    private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, int dwExtraInfo);

    [DllImport("user32.dll")]
    private static extern bool SetCursorPos(int x, int y);

    private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    private const uint MOUSEEVENTF_LEFTUP = 0x0004;

    private const int SRCCOPY = 0x00CC0020;
    private const int SM_CXSCREEN = 0;
    private const int SM_CYSCREEN = 1;
    private const int DIB_RGB_COLORS = 0;
    private const int BI_RGB = 0;

    [DllImport("user32.dll")]
    private static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")]
    private static extern IntPtr GetDesktopWindow();
    [DllImport("user32.dll")]
    private static extern IntPtr GetWindowDC(IntPtr hWnd);
    [DllImport("user32.dll")]
    private static extern IntPtr ReleaseDC(IntPtr hWnd, IntPtr hDC);
    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int nIndex);
    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateCompatibleDC(IntPtr hDC);
    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateCompatibleBitmap(IntPtr hDC, int nWidth, int nHeight);
    [DllImport("gdi32.dll")]
    private static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);
    [DllImport("gdi32.dll")]
    private static extern bool BitBlt(IntPtr hDestDC, int x, int y, int nWidth, int nHeight, IntPtr hSrcDC, int xSrc, int ySrc, int dwRop);
    [DllImport("gdi32.dll")]
    private static extern bool DeleteDC(IntPtr hDC);
    [DllImport("gdi32.dll")]
    private static extern bool DeleteObject(IntPtr hObject);
    [DllImport("gdi32.dll")]
    private static extern int GetDIBits(IntPtr hdc, IntPtr hbmp, uint uStartScan, uint cScanLines, IntPtr lpvBits, ref BITMAPINFO lpbi, uint uUsage);

    [StructLayout(LayoutKind.Sequential)]
    public struct BITMAPINFO
    {
        public BITMAPINFOHEADER bmiHeader;
        public int bmiColors;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct BITMAPINFOHEADER
    {
        public int biSize;
        public int biWidth;
        public int biHeight;
        public short biPlanes;
        public short biBitCount;
        public int biCompression;
        public int biSizeImage;
        public int biXPelsPerMeter;
        public int biYPelsPerMeter;
        public int biClrUsed;
        public int biClrImportant;
    }

    public static void Move(int x, int y)
    {
        SetProcessDPIAware();
        SetCursorPos(x, y);
    }

    public static async Task Click(int x, int y)
    {
        SetProcessDPIAware();
        Move(x, y);
        await Task.Delay(50);
        mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
        await Task.Delay(50);
        mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
    }

    public static async Task Drag(int startX, int startY, int endX, int endY)
    {
        SetProcessDPIAware();
        Move(startX, startY);
        await Task.Delay(200);
        mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
        int steps = 40;
        for (int i = 1; i <= steps; ++i)
        {
            int curX = startX + (endX - startX) * i / steps;
            int curY = startY + (endY - startY) * i / steps;
            Move(curX, curY);
            await Task.Delay(5);
        }
        mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
        await Task.Delay(200);
    }

    public static Mat CaptureScreen()
    {
        SetProcessDPIAware();
        int width = GetSystemMetrics(SM_CXSCREEN);
        int height = GetSystemMetrics(SM_CYSCREEN);

        IntPtr hDesktopWnd = GetDesktopWindow();
        IntPtr hDesktopDC = GetWindowDC(hDesktopWnd);
        IntPtr hMemoryDC = CreateCompatibleDC(hDesktopDC);
        IntPtr hBitmap = CreateCompatibleBitmap(hDesktopDC, width, height);
        IntPtr hOldBitmap = SelectObject(hMemoryDC, hBitmap);

        BitBlt(hMemoryDC, 0, 0, width, height, hDesktopDC, 0, 0, SRCCOPY);

        Mat mat = new(height, width, MatType.CV_8UC4);
        BITMAPINFO bmi = new();
        bmi.bmiHeader.biSize = Marshal.SizeOf<BITMAPINFOHEADER>();
        bmi.bmiHeader.biWidth = width;
        bmi.bmiHeader.biHeight = -height;
        bmi.bmiHeader.biPlanes = 1;
        bmi.bmiHeader.biBitCount = 32;
        bmi.bmiHeader.biCompression = BI_RGB;

        GetDIBits(hMemoryDC, hBitmap, 0, (uint)height, mat.Data, ref bmi, DIB_RGB_COLORS);

        SelectObject(hMemoryDC, hOldBitmap);
        DeleteObject(hBitmap);
        DeleteDC(hMemoryDC);
        ReleaseDC(hDesktopWnd, hDesktopDC);
        return mat;
    }
    private static Point2d _clipsColumnsTopLeft = new(823, 793);
    private static Point2d _clipsCardSize = new(100, 42);
    private static Point2d _clipsCardOffset = new(304, 62);
    private static Point2d _gatherRedDragonPos = new(1800, 320);
    private static Point2d _gatherWhiteDragonPos = new(1800, 480);
    private static Point2d _gatherGreenDragonPos = new(1800, 640);

    public static async Task DoOperation(Operation op, Board board)
    {
        switch (op.Type)
        {
            case OperationType.Gather:
                Point2d gatherPos = op.FromIndex switch
                {
                    0 => _gatherRedDragonPos,
                    1 => _gatherWhiteDragonPos,
                    2 => _gatherGreenDragonPos,
                    _ => throw new NotImplementedException($"Gather position not defined for index {op.FromIndex}"),
                };
                await Click((int)gatherPos.X, (int)gatherPos.Y);
                break;
            case OperationType.ColumnToColumn:
            {

                int fromCol = op.FromIndex;
                int toCol = op.ToIndex;
                Point2d fromTopLeft = new(
                    _clipsColumnsTopLeft.X + fromCol * _clipsCardOffset.X,
                    _clipsColumnsTopLeft.Y);
                Point2d toTopLeft = new(
                    _clipsColumnsTopLeft.X + toCol * _clipsCardOffset.X,
                    _clipsColumnsTopLeft.Y);
                int fromX = (int)(fromTopLeft.X + _clipsCardSize.X / 2);
                int fromY = (int)(fromTopLeft.Y + _clipsCardSize.Y / 2 + (board.Columns[fromCol].Count - op.Count) * _clipsCardOffset.Y);
                int toX = (int)(toTopLeft.X + _clipsCardSize.X / 2);
                int toY = (int)(toTopLeft.Y + _clipsCardSize.Y / 2 + board.Columns[toCol].Count * _clipsCardOffset.Y);
                await Drag(fromX, fromY, toX, toY);
                break;
            }
            case OperationType.ColumnToSingle:
            {
                int fromCol = op.FromIndex;
                int toIndex = op.ToIndex;
                Point2d fromTopLeft = new(
                    _clipsColumnsTopLeft.X + fromCol * _clipsCardOffset.X,
                    _clipsColumnsTopLeft.Y);
                int fromX = (int)(fromTopLeft.X + _clipsCardSize.X / 2);
                int fromY = (int)(fromTopLeft.Y + _clipsCardSize.Y / 2 + (board.Columns[fromCol].Count - op.Count) * _clipsCardOffset.Y);
                int toX = (int)(_clipsColumnsTopLeft.X + toIndex * _clipsCardOffset.X + _clipsCardSize.X / 2);
                int toY = 285;
                await Drag(fromX, fromY, toX, toY);
                break;
            }
            case OperationType.SingleToColumn:
            {
                int fromIndex = op.FromIndex;
                int toCol = op.ToIndex;
                int fromX = (int)(_clipsColumnsTopLeft.X + fromIndex * _clipsCardOffset.X + _clipsCardSize.X / 2);
                int fromY = 285;
                Point2d toTopLeft = new(
                    _clipsColumnsTopLeft.X + toCol * _clipsCardOffset.X,
                    _clipsColumnsTopLeft.Y);
                int toX = (int)(toTopLeft.X + _clipsCardSize.X / 2);
                int toY = (int)(toTopLeft.Y + _clipsCardSize.Y / 2 + board.Columns[toCol].Count * _clipsCardOffset.Y);
                await Drag(fromX, fromY, toX, toY);
                break;
            }
            case OperationType.SingleToStack:
            {
                int fromIndex = op.FromIndex;
                int toIndex = op.ToIndex;
                int fromX = (int)(_clipsColumnsTopLeft.X + fromIndex * _clipsCardOffset.X + _clipsCardSize.X / 2);
                int fromY = 285;
                int toX = (int)(2320 + (board.Order[toIndex]-1) * _clipsCardOffset.X + _clipsCardSize.X / 2);
                int toY = 285;
                await Drag(fromX, fromY, toX, toY);
                break;
            }
            case OperationType.ColumnToStack:
            {
                int fromCol = op.FromIndex;
                int toIndex = board.Columns[fromCol].Last().Color - CardColor.Black;
                Point2d fromTopLeft = new(
                    _clipsColumnsTopLeft.X + fromCol * _clipsCardOffset.X,
                    _clipsColumnsTopLeft.Y);
                int fromX = (int)(fromTopLeft.X + _clipsCardSize.X / 2);
                int fromY = (int)(fromTopLeft.Y + _clipsCardSize.Y / 2 + (board.Columns[fromCol].Count - op.Count) * _clipsCardOffset.Y);
                int toX = (int)(2320 + (board.Order[toIndex]-1) * _clipsCardOffset.X + _clipsCardSize.X / 2);
                int toY = 285;
                await Drag(fromX, fromY, toX, toY);
                break;
            }
            default:
                throw new NotImplementedException($"DragOperation not implemented for {op.Type}");
        }
    }

}
