# ABC Retail – abcretailapp

**Student:** ST10123645  
**Module:** CLDV7112w  
**Date:** 2025-08-12

A clean ASP.NET Core MVC app demonstrating Azure Storage services for a retail scenario.

## Features
- **Azure Tables:** Customers CRUD + seed 5
- **Azure Blobs:** Upload/list/delete + seed 5
- **Azure Queues:** Place orders + peek messages + seed 5
- **Azure Files:** Append logs + list daily log files + seed logs

## Quick Start
1. Install .NET 8 SDK and Visual Studio 2022 (ASP.NET workload).
2. Create an **Azure Storage Account** (standard v2).
3. In the storage account, ensure the following (names can be changed in `appsettings.json`):
   - **Table:** `Customers`
   - **Container:** `product-media`
   - **Queue:** `orders`
   - **File Share:** `logs`
4. Get the **connection string** from Azure Portal → Storage Account → *Access keys*.
5. Open the solution folder in Visual Studio.
6. Paste the connection string into `appsettings.json` → `ConnectionStrings:Storage`.
7. Run the app (F5).

## Seeding
Each section has a **Seed** button to quickly create ≥ 5 items for screenshots.

## Deploy to Azure App Service (Windows)
1. In Visual Studio: **Build** → **Publish** → **Azure** → **Azure App Service (Windows)**.
2. Create **New** App Service with .NET 8 runtime.
3. After publish, browse to the site URL.
4. Add the same `ConnectionStrings:Storage` in **Configuration** of your App Service.

## Screenshots to include
- Azure Table with 5+ rows
- Azure Blob container with 5+ blobs
- Azure Queue with 5+ messages
- Azure File Share with daily log file
- Web app pages (Customers, Products, Orders, Logs)
- App Service overview page

---

> Note: Bootstrap local files are placeholders. For production use a CDN or LibMan.
