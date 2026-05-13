# Holiday API

A production-ready .NET Core 9 Web API for retrieving and managing holiday information from the Nager.at service with MSSQL database backend.

## Features

- ✅ **API Integration**: Retrieves holiday data from [Nager.at Holiday API](https://date.nager.at/api)
- ✅ **Database Persistence**: Stores holidays in MSSQL with Entity Framework Core ORM
- ✅ **Last 3 Holidays**: Retrieve the last 3 celebrated public holidays for a country
- ✅ **Weekday Holidays**: Count public holidays not falling on weekends for multiple countries
- ✅ **Common Holidays**: Find deduplicated list of common holidays between two countries
- ✅ **Scalable Design**: Layered architecture with Domain, Application, and Infrastructure projects
- ✅ **Comprehensive Logging**: Detailed logging for debugging and monitoring
- ✅ **Swagger Documentation**: Full API documentation with interactive Swagger UI

## Architecture

```
HolidayAPI/
├── src/
   ├── HolidayAPI.Api/           # ASP.NET Core Web API
   ├── HolidayAPI.Application/   # Business logic and services
   ├── HolidayAPI.Domain/        # Domain entities and DTOs
   └── HolidayAPI.Infrastructure/ # Database and API client
```

### Project Structure

- **HolidayAPI.Domain**: Contains entities (`Holiday`) and DTOs (`HolidayApiDto`, `HolidayResponseDto`, etc.)
- **HolidayAPI.Infrastructure**: Contains:
  - `HolidayDbContext`: Entity Framework Core database context
  - `NagerApiClient`: HTTP client for Nager.at API integration
  - Database migrations
- **HolidayAPI.Application**: Contains:
  - `HolidayService`: Business logic for holiday operations
  - Service interfaces
- **HolidayAPI.Api**: Contains:
  - Controllers for API endpoints
  - Dependency injection configuration
  - Swagger/OpenAPI setup

## Prerequisites

- **.NET SDK 9.0** or higher
- **MSSQL Server 2022** 

## Installation & Setup

### Step 1: Clone the Repository

### step 2: Dependencies

- **Microsoft.EntityFrameworkCore** (9.0.0)
- **Microsoft.EntityFrameworkCore.SqlServer** (9.0.0)
- **Polly** (for resilience policies)
- **Swagger/OpenAPI** (for API documentation)

### Step 3: Database Connection

Update the connection string in `appsettings.json`:


{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=HolidayDb;User Id=sa;Password=YourStrongPassword123!;TrustServerCertificate=True;"
  }
}


### Logging

Adjust logging levels in `appsettings.json`:


{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}


### Step 4: Build the Solution

### Step 5: Navigate to `https://localhost:{yourport}/swagger` in your browser.




 API Endpoints

1. **Get Last 3 Celebrated Holidays:**


Retrieves the last 3 celebrated public holidays for a specific country.

http
GET /api/holidays/last-three/{countryCode}


**Parameters:**
- countryCode: (required): country code (e.g., "AT")

**Example Response:**
json
[
  {
    "date": "2026-12-25",
    "localName": "Weihnachten",
    "name": "Christmas Day",
    "countryCode": "AT"
  },
  {
    "date": "2026-12-26",
    "localName": "Stefanitag",
    "name": "St. Stephen's Day",
    "countryCode": "AT"
  },
  {
    "date": "2026-11-01",
    "localName": "Allerheiligen",
    "name": "All Saints' Day",
    "countryCode": "AT"
  }
]


2. **Get Public Holidays Not on Weekends:**

Returns the count of public holidays not falling on weekends for given countries in a specific year, sorted in descending order.

http
GET /api/holidays/weekday-count?year=2026&countryCodes=AT,DE,US


**Parameters:**
- year: (required): The year to filter by
- countryCodes: (required): Comma-separated country codes

**Example Response:**
json
[
  {
    "countryCode": "AT",
    "publicHolidaysNotOnWeekend": 8
  },
  {
    "countryCode": "DE",
    "publicHolidaysNotOnWeekend": 7
  },
  {
    "countryCode": "US",
    "publicHolidaysNotOnWeekend": 6
  }
]


3. **Get Common Holidays Between Two Countries**

Returns the deduplicated list of holidays celebrated on the same dates in both countries.

http
GET /api/holidays/common/{countryCode1}/{countryCode2}


**Parameters:**
- countryCode1: (required): country code
- countryCode2: (required): country code

**Example Response:**
json
[
  {
    "date": "2026-01-01",
    "firstCountryLocalName": "Neujahr",
    "firstCountryName": "New Year's Day",
    "secondCountryLocalName": "Neujahrstag",
    "secondCountryName": "New Year's Day"
  },
  {
    "date": "2026-12-25",
    "firstCountryLocalName": "Weihnachten",
    "firstCountryName": "Christmas Day",
    "secondCountryLocalName": "Weihnachtstag",
    "secondCountryName": "Christmas Day"
  }
]



## Database Schema

### Holiday Table

| Column | Type | Notes |
|--------|------|-------|
| Id | INT (PK) | Primary key, auto-generated |
| Date | DATETIME | Holiday date |
| LocalName | VARCHAR(255) | Local name in country's language |
| Name | VARCHAR(255) | English name |
| CountryCode | CHAR(2) | ISO 3166-1 alpha-2 code |
| Fixed | BIT | Whether the date is fixed annually |
| Global | BIT | Whether it's globally observed in country |
| Counties | VARCHAR(500) | Comma-separated counties where observed |
| LaunchYear | INT (nullable) | Year the holiday was introduced |
| Types | VARCHAR(100) | Comma-separated types (e.g., "Public") |
| DayOfWeek | INT | Day of week (0=Sunday, 6=Saturday) |
| LastSyncedAt | DATETIME | Last sync timestamp |

**Indexes:**
- `(CountryCode, Date)` - Unique composite index
- `CountryCode` - For country lookups
- `Date` - For date range queries
- `(CountryCode, Global)` - For global holiday queries



## Performance Considerations

- **Indexes**: The `Holiday` table includes strategic indexes for common query patterns
- **Connection Pooling**: Entity Framework Core automatically manages connection pooling
- **Retry Policy**: HTTP client has retry policy with exponential backoff for API calls
- **Async Operations**: All database operations are async for better scalability
- **Query Optimization**: LINQ queries are optimized to execute on the database

## Error Handling

The API provides comprehensive error responses:

{
  "message": "Description of the error"
}


**Common Status Codes:**
- `200 OK` - Successful request
- `400 Bad Request` - Invalid parameters
- `404 Not Found` - No data found
- `500 Internal Server Error` - Server-side error



"# test" 
"# HolidayAPI" 
