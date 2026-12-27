# Stokvel – Group Savings Manager

A simple app that replaces the paper stokvel book. It records members, their monthly payments and whose turn it is to be paid. It works offline and keeps the data on the device.

> **This app is a work in progress.** The interface is still being improved and more features are being put together.

## Screenshots

| Home | Members | Payments |
|---|---|---|
| <img src="screenshots/home.png" width="240" alt="Home screen"> | <img src="screenshots/members.png" width="240" alt="Members screen"> | <img src="screenshots/payments.png" width="240" alt="Payments screen"> |

| Payout schedule | Payout check |
|---|---|
| <img src="screenshots/payouts.png" width="240" alt="Payout schedule"> | <img src="screenshots/payout-blocked.png" width="240" alt="Message shown when the month is not fully paid"> |

The names shown are made-up test members.

## What it does now

- Add and remove members and set the payout order
- Record full or partial monthly payments of up to R500 per member
- Show the payment history and the money in the pot
- Show the payout schedule
- Block a payout until the month is fully paid
- Lock the member list once the first payment is recorded

## Improvements and features still to come

**Interface**
- Member cards showing who has paid and who still owes
- Icons on the bottom tabs
- A progress bar for the month’s collection
- Clearer messages when a list is empty or the member list is locked
- A matching status bar colour

**Features**
- Edit member details
- Set the monthly amount inside the app
- Correct a payment entered by mistake
- Record group expenses in a full ledger
- PDF statements, reports and receipts
- Backup and restore
- PIN protection
- Start a new cycle
- Windows desktop testing

**Please note:** there is no backup yet, so uninstalling the app deletes the records.

## Built with

C#, .NET MAUI, XAML and SQLite

## How to run

1. Open the project in Visual Studio with the .NET MAUI workload (.NET 10).
2. Restore the NuGet packages.
3. Choose an Android emulator or phone and press Run.
