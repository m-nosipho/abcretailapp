# CLDV7112w – Project Submission

**Student Number:** ST10123645  
**Module Code:** CLDV7112w  
**App Name:** abcretailapp  
**Deployed URL:** https://<your-app-service>.azurewebsites.net  
**GitHub Repository:** https://github.com/<your-username>/abcretailapp

## 1. Overview
This project implements a retail admin portal using Azure Storage services (Tables, Blobs, Queues, Files).

## 2. Architecture
- Azure Table Storage: Customers (partitioned by "Retail")
- Azure Blob Storage: Product media (public read)
- Azure Queue Storage: Order messages (JSON)
- Azure File Shares: Daily log files under `/system-logs`

## 3. Evidence (Screenshots)
Paste screenshots under each heading:
- Customers (5+ rows) – Azure Portal and App page
- Product Blobs (5+ blobs) – Azure Portal and App page
- Queue (5+ messages) – Azure Portal and App page
- File Share (log file) – Azure Portal and App page
- Azure App Service – App overview and Configuration

## 4. Deployment Notes
- App Service (Windows, .NET 8)
- Connection string stored in App Service Configuration
- Public access for blob container set to **Blob**

## 5. Reflection
Briefly explain scalability, reliability, and cost considerations.
