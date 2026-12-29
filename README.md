# Currency API Tester

WinForms application for testing Exchange Rate API responses.

## 📌 Project Overview

This application allows users to send requests to a public currency exchange API and automatically validate the response using predefined test cases.

The project demonstrates:
- API integration using HttpClient
- JSON deserialization
- Separation of concerns (UI vs test logic)
- Basic automated validation checks

---

## 🧪 Implemented Tests

The application performs the following checks:

1. Response object is not null
2. Rates collection is not null
3. Specific currency (UAH) exists in response
4. API result status is "success"
5. 8 NUnit test cases for response parsing. They run without internet.
dotnet test ApiRatesWinForms.slnx

Each test returns:
- Test name
- Pass/Fail status
- Message

---

## 🛠 Technologies Used

- C#
- .NET
- WinForms
- HttpClient
- System.Text.Json
---
## 🏗 Architecture

The project follows a simple layered structure:

- UI Layer → Form1
- Test Logic Layer → ApiTestSuite
- Models → ExchangeRateResponse, TestResult

Business logic is separated from the UI, allowing reuse and easier extension.

---
## ▶ How to Run
1. Clone repository
2. Open solution in Visual Studio
3. Build and run

Or build Release and run the generated .exe file.
---

## 🎯 Purpose
This project was created as a practice exercise to strengthen API testing skills and understand basic architecture principles in C#.