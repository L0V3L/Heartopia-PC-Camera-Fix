using BepInEx;
using BepInEx.Unity.IL2CPP;
using UnityEngine;
using System;
using System.Runtime.InteropServices;

namespace Lovel.Heartopia.InputFix
{
    [BepInPlugin("com.lovel.heartopiainputfix", "Heartopia InputFix (Pro)", "2.5.0")]
    public class MouseLockPlugin : BasePlugin
    {
        public override void Load()
        {
            Log.LogInfo("========================================");
            Log.LogInfo("   LOVEL - Heartopia InputFix v2.5.0   ");
            Log.LogInfo("             Licenciado                 ");
            Log.LogInfo("========================================");

            AddComponent<MouseLockBehaviour>();
        }
    }

    public class MouseLockBehaviour : MonoBehaviour
    {
        public static bool isLocked = false;
        private bool altWasPressed = false;
        private int skipFrames = 0;

        [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")] private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);
        [DllImport("user32.dll")] private static extern bool SetCursorPos(int X, int Y);
        [DllImport("user32.dll")] private static extern IntPtr GetActiveWindow();
        [DllImport("user32.dll")] private static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);

        public delegate IntPtr WndProcDelegate(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr")] private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
        [DllImport("user32.dll", EntryPoint = "SetWindowLong")] private static extern IntPtr SetWindowLong32(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
        [DllImport("user32.dll")] private static extern IntPtr CallWindowProc(IntPtr lpPrevWndFunc, IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        private const int GWLP_WNDPROC = -4;
        private const uint WM_LBUTTONDOWN = 0x0201;
        private const uint WM_LBUTTONUP = 0x0202;
        private const uint WM_LBUTTONDBLCLK = 0x0203;

        private const int VK_MENU = 0x12;
        private const uint INPUT_MOUSE = 0;
        private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
        private const uint MOUSEEVENTF_RIGHTUP = 0x0010;

        [StructLayout(LayoutKind.Sequential)] public struct POINT { public int x; public int y; }
        [StructLayout(LayoutKind.Sequential)] private struct INPUT { public uint type; public MOUSEINPUT mi; }
        [StructLayout(LayoutKind.Sequential)] private struct MOUSEINPUT { public int dx; public int dy; public uint mouseData; public uint dwFlags; public uint time; public IntPtr dwExtraInfo; }

        private WndProcDelegate newWndProc;
        private IntPtr oldWndProc = IntPtr.Zero;
        private IntPtr hwnd;

        void Start()
        {
            hwnd = GetActiveWindow();
            if (hwnd != IntPtr.Zero)
            {
                newWndProc = new WndProcDelegate(WndProcHook);
                IntPtr fnPtr = Marshal.GetFunctionPointerForDelegate(newWndProc);
                if (IntPtr.Size == 8) oldWndProc = SetWindowLongPtr64(hwnd, GWLP_WNDPROC, fnPtr);
                else oldWndProc = SetWindowLong32(hwnd, GWLP_WNDPROC, fnPtr);
            }
        }

        private IntPtr WndProcHook(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            if (isLocked && (msg == WM_LBUTTONDOWN || msg == WM_LBUTTONUP || msg == WM_LBUTTONDBLCLK))
                return IntPtr.Zero;

            return (oldWndProc != IntPtr.Zero) ? CallWindowProc(oldWndProc, hWnd, msg, wParam, lParam) : IntPtr.Zero;
        }

        void Update()
        {
            bool altIsDown = (GetAsyncKeyState(VK_MENU) & 0x8000) != 0;

            if (altIsDown && !altWasPressed) ToggleCameraMode();
            altWasPressed = altIsDown;

            if (isLocked && GetActiveWindow() != hwnd) ToggleCameraMode();

            if (isLocked)
            {
                if (skipFrames > 0)
                {
                    skipFrames--;
                    if (skipFrames == 0) SendMouseAction(MOUSEEVENTF_RIGHTDOWN);
                    return;
                }
                CheckTreadmill();
            }
        }

        private void ToggleCameraMode()
        {
            isLocked = !isLocked;
            if (isLocked)
            {
                Cursor.lockState = CursorLockMode.Confined;
                Cursor.visible = false;
                skipFrames = 0;
                SendMouseAction(MOUSEEVENTF_RIGHTDOWN);
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                skipFrames = 0;
                SendMouseAction(MOUSEEVENTF_RIGHTUP);
            }
        }

        private void CheckTreadmill()
        {
            Vector3 pos = Input.mousePosition;
            int width = Screen.width;
            int height = Screen.height;
            float margin = 100f;

            if (pos.x < margin || pos.x > width - margin || pos.y < margin || pos.y > height - margin)
            {
                SendMouseAction(MOUSEEVENTF_RIGHTUP);

                POINT centerPoint = new POINT { x = width / 2, y = height / 2 };
                ClientToScreen(hwnd, ref centerPoint);
                SetCursorPos(centerPoint.x, centerPoint.y);

                skipFrames = 1;
            }
        }

        private void SendMouseAction(uint flag)
        {
            INPUT[] input = new INPUT[1];
            input[0].type = INPUT_MOUSE;
            input[0].mi.dwFlags = flag;
            SendInput(1, input, Marshal.SizeOf(typeof(INPUT)));
        }

        void OnDestroy()
        {
            if (isLocked) SendMouseAction(MOUSEEVENTF_RIGHTUP);
            if (oldWndProc != IntPtr.Zero && hwnd != IntPtr.Zero)
            {
                if (IntPtr.Size == 8) SetWindowLongPtr64(hwnd, GWLP_WNDPROC, oldWndProc);
                else SetWindowLong32(hwnd, GWLP_WNDPROC, oldWndProc);
            }
        }
    }
}