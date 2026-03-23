@echo off
echo ========================================
echo 文本扩展器 - 调试模式启动
echo ========================================
echo.

cd TextExpander\bin\Release\net48

if not exist TextExpander.exe (
    echo ❌ 未找到 TextExpander.exe
    echo 请先运行 build.bat 编译项目
    pause
    exit /b 1
)

echo ✅ 找到 TextExpander.exe
echo.
echo 正在启动调试输出...
echo.
echo ========================================
echo ⚠️  提示：请同时运行 DebugView 查看输出
echo ========================================
echo.
echo DebugView 下载地址：
echo   https://docs.microsoft.com/en-us/sysinternals/downloads/debugview
echo.
echo 在 DebugView 中勾选：Capture → Capture Win32
echo.
echo 按任意键启动程序（需要管理员权限）...
pause >nul

echo.
echo 正在启动 TextExpander.exe...
echo.

:: 请求管理员权限（如果当前不是管理员）
net session >nul 2>&1
if %errorLevel% == 0 (
    echo 当前已是管理员权限
) else (
    echo 正在请求管理员权限...
    powershell -Command "Start-Process '.\TextExpander.exe' -Verb RunAs"
    echo 已在新窗口中启动（管理员权限）
    pause
    exit /b 0
)

:: 直接启动（已是管理员）
TextExpander.exe
echo.
echo 程序已退出
pause