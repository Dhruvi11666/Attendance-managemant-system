# Push this project to GitHub

## 1. Git is installed

Git was installed via winget. If `git` is not recognized in your terminal:

- **Close and reopen** your terminal (or Cursor), or
- Use a **new** PowerShell window.

---

## 2. Set your Git identity (required once)

Replace with your real name and the email used for GitHub:

```powershell
git config --global user.email "your-email@example.com"
git config --global user.name "Your Name"
```

---

## 3. Create a repo on GitHub

1. Go to [github.com](https://github.com) and sign in.
2. Click **+** → **New repository**.
3. Name it (e.g. `AttendanceSystem`), leave it empty (no README), click **Create repository**.
4. Copy the repo URL, e.g. `https://github.com/YOUR_USERNAME/AttendanceSystem.git`

---

## 4. Add remote and push

In a terminal, from your project folder `D:\NEW`:

```powershell
cd D:\NEW

# Add your GitHub repo (replace with your URL)
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPO_NAME.git

# Push (first time)
git push -u origin main
```

If you use **SSH** instead of HTTPS:

```powershell
git remote add origin git@github.com:YOUR_USERNAME/YOUR_REPO_NAME.git
git push -u origin main
```

---

## 5. If you haven't committed yet

The repo is already initialized with an initial commit. If you need to commit again:

```powershell
cd D:\NEW
git add -A
git commit -m "Your message"
git push
```

---

## 6. If `git` is still not recognized

Use the full path:

```powershell
& "C:\Program Files\Git\bin\git.exe" --version
```

Or add Git to your current session PATH:

```powershell
$env:Path += ";C:\Program Files\Git\bin"
```

Then run `git` as usual.
