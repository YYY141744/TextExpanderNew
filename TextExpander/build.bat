@echo off
echo ========================================
echo 文本扩展器 - 编译工具
echo ========================================
echo.

cd TextExpander

echo 步骤1：清理旧编译文件...
if exist bin rmdir /s /q bin
if exist obj rmdir /s /q obj
echo ✅ 清理完成

echo.
echo 步骤2：开始编译...
dotnet build -c Release

if %errorlevel% neq 0 (
    echo.
    echo ❌ 编译失败！请确保已安装.NET Framework 4.8或更高版本。
    echo.
    pause
    exit /b 1
)

echo.
echo ========================================
echo ✅ 编译成功！
echo ========================================
echo.
echo 程序位置：
echo   TextExpander\bin\Release\net48\TextExpander.exe
echo.
echo ⚠️  重要：必须以管理员身份运行！
echo.
echo 启动方法：
echo   方法1：双击 快速测试.bat
echo   方法2：右键 TextExpander.exe → 以管理员身份运行
echo   方法3：运行 run_debug.bat（带调试输出）
echo.
echo 调试方法：
echo   下载 DebugView 查看实时输出
echo   https://docs.microsoft.com/en-us/sysinternals/downloads/debugview
echo.
echo 使用说明：
echo   1. 以管理员身份运行 TextExpander.exe
echo   2. 双击系统托盘图标
echo   3. 查看或添加规则
echo   4. 在任何地方输入触发词测试
echo.
pause