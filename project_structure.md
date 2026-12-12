# 📁 wpfw-backend-frontend - Project Structure

*Generated on: 12/11/2026, 7:50:48 PM*

## 📋 Quick Overview

| Metric | Value |
|--------|-------|
| 📄 Total Files | 130 |
| 📁 Total Folders | 40 |
| 🌳 Max Depth | 5 levels |
| 🛠️ Tech Stack | React, CSS, Node.js |

## ⭐ Important Files

- 🟡 🚫 **.gitignore** - Git ignore rules
- 🟡 🐳 **docker-compose.yml** - Docker compose
- 🟡 🚫 **.gitignore** - Git ignore rules
- 🟡 🔒 **package-lock.json** - Dependency lock
- 🔴 📦 **package.json** - Package configuration
- 🔴 📖 **README.md** - Project documentation

## 📊 File Statistics

### By File Type

- 📄 **.cs** (Other files): 73 files (56.2%)
- ⚛️ **.jsx** (React JSX files): 19 files (14.6%)
- 📜 **.js** (JavaScript files): 6 files (4.6%)
- ⚙️ **.json** (JSON files): 5 files (3.8%)
- 🎨 **.svg** (SVG images): 4 files (3.1%)
- 📄 **.txt** (Text files): 3 files (2.3%)
- 🚫 **.gitignore** (Git ignore): 2 files (1.5%)
- 🐳 **.dockerignore** (Docker ignore): 2 files (1.5%)
- 📄 **.csproj** (Other files): 2 files (1.5%)
- 📄 **.** (Other files): 2 files (1.5%)
- 📄 **.pem** (Other files): 2 files (1.5%)
- 🎨 **.css** (Stylesheets): 2 files (1.5%)
- 📄 **.http** (Other files): 1 files (0.8%)
- 📄 **.slnx** (Other files): 1 files (0.8%)
- ⚙️ **.yml** (YAML files): 1 files (0.8%)
- 🌐 **.html** (HTML files): 1 files (0.8%)
- 📄 **.conf** (Other files): 1 files (0.8%)
- 📖 **.md** (Markdown files): 1 files (0.8%)
- 🖼️ **.png** (PNG images): 1 files (0.8%)
- 🖼️ **.jpeg** (JPEG images): 1 files (0.8%)

### By Category

- **Other**: 82 files (63.1%)
- **React**: 19 files (14.6%)
- **Config**: 6 files (4.6%)
- **JavaScript**: 6 files (4.6%)
- **Assets**: 6 files (4.6%)
- **DevOps**: 4 files (3.1%)
- **Docs**: 4 files (3.1%)
- **Styles**: 2 files (1.5%)
- **Web**: 1 files (0.8%)

### 📁 Largest Directories

- **root**: 130 files
- **backend**: 83 files
- **backend\backend_portfolio**: 73 files
- **backend\backend_portfolio\functions**: 50 files
- **frontend**: 43 files

## 🌳 Directory Structure

```
wpfw-backend-frontend/
├── 🟡 🚫 **.gitignore**
├── 📂 backend/
│   ├── 🐳 .dockerignore
│   ├── 📂 backend_portfolio/
│   │   ├── ⚙️ appsettings.Development.json
│   │   ├── ⚙️ appsettings.json
│   │   ├── 📄 backend_portfolio.csproj
│   │   ├── 📄 backend_portfolio.http
│   │   ├── 📂 data/
│   │   │   ├── 📄 DbSeeder.cs
│   │   │   ├── 📄 Policies.cs
│   │   │   └── 📄 PortDB.cs
│   │   ├── 📂 functions/
│   │   │   ├── 📂 blog/
│   │   │   │   ├── 📂 CreateBlog/
│   │   │   │   │   ├── 📄 CreateBlogEndpoint.cs
│   │   │   │   │   ├── 📄 CreateBlogHandler.cs
│   │   │   │   │   ├── 📄 CreateBlogRequest.cs
│   │   │   │   │   └── 📄 CreateBlogResponse.cs
│   │   │   │   ├── 📂 DeleteBlog/
│   │   │   │   │   ├── 📄 DeleteBlogEndpoint.cs
│   │   │   │   │   └── 📄 DeleteBlogHandler.cs
│   │   │   │   ├── 📂 GetBlog/
│   │   │   │   │   ├── 📄 GetBlogEndpoint.cs
│   │   │   │   │   ├── 📄 GetBlogHandler.cs
│   │   │   │   │   └── 📄 GetBlogResponse.cs
│   │   │   │   ├── 📂 GetBlogs/
│   │   │   │   │   ├── 📄 GetBlogsEndpoint.cs
│   │   │   │   │   ├── 📄 GetBlogsHandler.cs
│   │   │   │   │   └── 📄 GetBlogsResponse.cs
│   │   │   │   ├── 📂 PatchBlog/
│   │   │   │   │   ├── 📄 PatchBlogEndpoint.cs
│   │   │   │   │   ├── 📄 PatchBlogHandler.cs
│   │   │   │   │   └── 📄 PatchBlogRequest.cs
│   │   │   │   └── 📂 UpdateBlog/
│   │   │   │   │   ├── 📄 UpdateBlogEndpoint.cs
│   │   │   │   │   ├── 📄 UpdateBlogHandler.cs
│   │   │   │   │   └── 📄 UpdateBlogRequest.cs
│   │   │   ├── 📄 Endpoints.cs
│   │   │   ├── 📂 project/
│   │   │   │   ├── 📂 CreateProject/
│   │   │   │   │   ├── 📄 CreateProjectEndpoint.cs
│   │   │   │   │   ├── 📄 CreateProjectHandler.cs
│   │   │   │   │   ├── 📄 CreateProjectRequest.cs
│   │   │   │   │   └── 📄 CreateProjectResponse.cs
│   │   │   │   ├── 📂 DeleteProject/
│   │   │   │   │   ├── 📄 DeleteProjectEndpoint.cs
│   │   │   │   │   └── 📄 DeleteProjectHandler.cs
│   │   │   │   ├── 📂 GetProject/
│   │   │   │   │   ├── 📄 GetProjectEndpoint.cs
│   │   │   │   │   ├── 📄 GetProjectHandler.cs
│   │   │   │   │   └── 📄 GetProjectResponse.cs
│   │   │   │   ├── 📂 GetProjects/
│   │   │   │   │   ├── 📄 GetProjectsEndpoint.cs
│   │   │   │   │   ├── 📄 GetProjectsHandler.cs
│   │   │   │   │   └── 📄 GetProjectsResponse.cs
│   │   │   │   ├── 📂 PatchProject/
│   │   │   │   │   ├── 📄 PatchProjectEndpoint.cs
│   │   │   │   │   ├── 📄 PatchProjectHandler.cs
│   │   │   │   │   └── 📄 PatchProjectRequest.cs
│   │   │   │   └── 📂 UpdateProject/
│   │   │   │   │   ├── 📄 UpdateProjectEndpoint.cs
│   │   │   │   │   ├── 📄 UpdateProjectHandler.cs
│   │   │   │   │   └── 📄 UpdateProjectRequest.cs
│   │   │   └── 📂 UserManager/
│   │   │   │   ├── 📂 GetUser/
│   │   │   │   │   ├── 📄 GetUserEndpoint.cs
│   │   │   │   │   ├── 📄 GetUserHandler.cs
│   │   │   │   │   └── 📄 GetUserResponse.cs
│   │   │   │   ├── 📂 LoginUser/
│   │   │   │   │   ├── 📄 LoginUserEndpoint.cs
│   │   │   │   │   ├── 📄 LoginUserHandler.cs
│   │   │   │   │   └── 📄 LogInUserRequest.cs
│   │   │   │   ├── 📂 LogoutUser/
│   │   │   │   │   ├── 📄 LogoutUserEndpoint.cs
│   │   │   │   │   ├── 📄 LogoutUserHandler.cs
│   │   │   │   │   └── 📄 LogoutUserRequest.cs
│   │   │   │   └── 📂 RegisterUser/
│   │   │   │   │   ├── 📄 RegisterUserEndpoint.cs
│   │   │   │   │   ├── 📄 RegisterUserHandler.cs
│   │   │   │   │   ├── 📄 RegisterUserRequest.cs
│   │   │   │   │   └── 📄 RegisterUserResponse.cs
│   │   ├── 📂 Migrations/
│   │   │   ├── 📄 20261120164334_InitialCreate.cs
│   │   │   ├── 📄 20261120164334_InitialCreate.Designer.cs
│   │   │   ├── 📄 20261120164504_removeUsers.cs
│   │   │   ├── 📄 20261120164504_removeUsers.Designer.cs
│   │   │   ├── 📄 20261120164618_removeUser2.cs
│   │   │   ├── 📄 20261120164618_removeUser2.Designer.cs
│   │   │   ├── 📄 20261120190558_AddIdentity.cs
│   │   │   ├── 📄 20261120190558_AddIdentity.Designer.cs
│   │   │   ├── 📄 20261129195822_addtestdatabase.cs
│   │   │   ├── 📄 20261129195822_addtestdatabase.Designer.cs
│   │   │   └── 📄 PortDBModelSnapshot.cs
│   │   ├── 📂 Models/
│   │   │   ├── 📄 blog.cs
│   │   │   ├── 📄 project.cs
│   │   │   └── 📄 user.cs
│   │   ├── 📄 Program.cs
│   │   └── 📂 Properties/
│   │   │   └── ⚙️ launchSettings.json
│   ├── 📄 backend_portfolio.slnx
│   ├── 📂 backend_portfolio.Tests/
│   │   ├── 📄 ApiCollection.cs
│   │   ├── 📄 ApiFactory.cs
│   │   ├── 📄 backend_portfolio.Tests.csproj
│   │   ├── 📄 BlogTests.cs
│   │   ├── 📄 ProjectTests.cs
│   │   └── 📄 UserTests.cs
│   ├── 🟡 🐳 **docker-compose.yml**
│   └── 📄 Dockerfile.txt
├── 📖 docs/
│   ├── 📄 .project_structure_ignore
│   └── 📄 project_structure.txt
├── 📂 frontend/
│   ├── 🐳 .dockerignore
│   ├── 🟡 🚫 **.gitignore**
│   ├── 📄 Dockerfile.txt
│   ├── 📜 eslint.config.js
│   ├── 🌐 index.html
│   ├── 📄 localhost+2-key.pem
│   ├── 📄 localhost+2.pem
│   ├── 📄 nginx.conf
│   ├── 🟡 🔒 **package-lock.json**
│   ├── 🔴 📦 **package.json**
│   ├── 🌐 public/
│   │   ├── 🎨 favicon.svg
│   │   └── 🎨 icons.svg
│   ├── 🔴 📖 **README.md**
│   ├── 📁 src/
│   │   ├── 🔌 api/
│   │   │   ├── 📜 auth.js
│   │   │   ├── 📜 blogs.js
│   │   │   ├── 📜 client.js
│   │   │   └── 📜 projects.js
│   │   ├── 🎨 App.css
│   │   ├── ⚛️ App.jsx
│   │   ├── 📦 assets/
│   │   │   ├── 🖼️ hero.png
│   │   │   ├── 🎨 react.svg
│   │   │   ├── 🖼️ self.jpeg
│   │   │   └── 🎨 vite.svg
│   │   ├── 📂 auth/
│   │   │   └── ⚛️ AuthContext.jsx
│   │   ├── 🧩 components/
│   │   │   ├── 📂 Blog/
│   │   │   │   ├── ⚛️ BlogCard.jsx
│   │   │   │   └── ⚛️ BlogForm.jsx
│   │   │   ├── 📂 Project/
│   │   │   │   ├── ⚛️ ProjectCard.jsx
│   │   │   │   └── ⚛️ ProjectForm.jsx
│   │   │   └── ⚛️ ProtectedRoute.jsx
│   │   ├── 🎨 index.css
│   │   ├── ⚛️ main.jsx
│   │   └── 📄 pages/
│   │   │   ├── 📂 Blog/
│   │   │   │   ├── ⚛️ BlogDeletePage.jsx
│   │   │   │   ├── ⚛️ BlogFormPage.jsx
│   │   │   │   ├── ⚛️ BlogPage.jsx
│   │   │   │   └── ⚛️ BlogsPage.jsx
│   │   │   ├── ⚛️ HomePage.jsx
│   │   │   ├── ⚛️ LoginPage.jsx
│   │   │   ├── 📂 Project/
│   │   │   │   ├── ⚛️ ProjectDeletePage.jsx
│   │   │   │   ├── ⚛️ ProjectFormPage.jsx
│   │   │   │   ├── ⚛️ ProjectPage.jsx
│   │   │   │   └── ⚛️ ProjectsPage.jsx
│   │   │   └── ⚛️ RegisterPage.jsx
│   └── 📜 vite.config.js
└── 📄 readme
```

## 📖 Legend

### File Types
- 🚫 DevOps: Git ignore
- 🐳 DevOps: Docker ignore
- ⚙️ Config: JSON files
- 📄 Other: Other files
- ⚙️ Config: YAML files
- 📄 Docs: Text files
- 📜 JavaScript: JavaScript files
- 🌐 Web: HTML files
- 🎨 Assets: SVG images
- 📖 Docs: Markdown files
- 🎨 Styles: Stylesheets
- ⚛️ React: React JSX files
- 🖼️ Assets: PNG images
- 🖼️ Assets: JPEG images

### Importance Levels
- 🔴 Critical: Essential project files
- 🟡 High: Important configuration files
- 🔵 Medium: Helpful but not essential files
