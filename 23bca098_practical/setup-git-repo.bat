@echo off
echo Setting up Git repository for C# Projects...

REM Initialize git repository
git init

REM Add all files to staging
git add .

REM Create initial commit
git commit -m "Initial commit: C# Console and Windows Forms projects"

echo.
echo Repository initialized successfully!
echo.
echo To push to GitHub:
echo 1. Create a new repository on GitHub
echo 2. Copy the repository URL
echo 3. Run: git remote add origin [YOUR_GITHUB_REPO_URL]
echo 4. Run: git branch -M main
echo 5. Run: git push -u origin main
echo.
pause