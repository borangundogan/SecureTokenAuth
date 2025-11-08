# SecureTokenAuth 🔐

A minimal **offline token-based authentication** and license validation system.

---

### 🧩 Overview
`SecureTokenAuth` provides a simple mechanism to generate and verify access tokens locally.  
Tokens are signed with **HMAC-SHA256** and include user, device, access level, and expiry information — allowing offline validation without any network dependency.

---

### ⚙️ Features
- Offline HMAC-SHA256 token verification  
- Encodes user, device, and access level  
- Tokens expire automatically  
- Portable and dependency-free

---

### 🚀 Run
```bash
dotnet new console -n SecureTokenAuth
dotnet run
