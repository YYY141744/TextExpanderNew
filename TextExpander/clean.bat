@echo off
echo 清理编译缓存...
echo.

cd TextExpander

if exist bin (
    rmdir /s /q bin
    echo 已清理 bin 目录
)

if exist obj (
    rmdir /s /q obj
    echo 已清理 obj 目录
)

echo.
echo 清理完成！
echo 请重新编译项目。
echo.
pause