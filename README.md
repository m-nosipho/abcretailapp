# ABC Retail (CLDV7112w)

Student: ST10123645  
Module: CLDV7112w

## Live site
- [https://<your-app-name>.azurewebsites.net](https://abcretailapplication-awgefnctcpewgecn.southafricanorth-01.azurewebsites.net/Customers)

## What this app does
Back-office web app that demonstrates Azure Storage services:
- **Table Storage:** Customers, Products, PlacedOrders
- **Blob Storage:** Product images
- **Queue Storage:** Order & Low-Stock messages
- **File Shares:** Application logs (daily rolling `log-YYYYMMDD-*.txt`)

## How to run locally
1. Clone the repo  
   `git clone https://github.com/m-nosipho/abcretailapp.git`
2. `cd abcretailapp`
3. Add the storage connection string via User Secrets:
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set your connection string
