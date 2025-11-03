Write-Host "Setting up Git repository for C# Projects..." -ForegroundColor Green

try {
    # Initialize git repository
    git init
    Write-Host "Git repository initialized." -ForegroundColor Green
    
    # Add all files to staging
    git add .
    Write-Host "Files added to staging area." -ForegroundColor Green
    
    # Create initial commit
    git commit -m "Initial commit: C# Console and Windows Forms projects"
    Write-Host "Initial commit created." -ForegroundColor Green
    
    Write-Host ""
    Write-Host "Repository setup completed successfully!" -ForegroundColor Green
    Write-Host ""
    Write-Host "To push to GitHub:" -ForegroundColor Yellow
    Write-Host "1. Create a new repository on GitHub" -ForegroundColor White
    Write-Host "2. Copy the repository URL" -ForegroundColor White
    Write-Host "3. Run: git remote add origin [YOUR_GITHUB_REPO_URL]" -ForegroundColor White
    Write-Host "4. Run: git branch -M main" -ForegroundColor White
    Write-Host "5. Run: git push -u origin main" -ForegroundColor White
}
catch {
    Write-Host "Error: $_" -ForegroundColor Red
    Write-Host "Make sure Git is installed and available in your PATH." -ForegroundColor Yellow
}

Write-Host ""
Read-Host "Press Enter to continue"