# MyFirstApi — API Specification

> **Base URL:** `https://localhost:{port}/api`
>
> **Authentication:** Cookie-based (ASP.NET Identity). All authenticated endpoints require the `.AspNetCore.Identity.Application` cookie to be sent with requests.
>
> **CORS:** Configured for `http://127.0.0.1:5503` with `AllowCredentials`. Frontend must use `credentials: 'include'` (fetch) or `withCredentials: true` (axios).

---

## Table of Contents

- [Authentication](#authentication)
  - [POST /api/Auth/register](#post-apiauthregister)
  - [POST /api/Auth/login](#post-apiauthlogin)
- [Users (Protected)](#users-protected)
  - [GET /api/Users](#get-apiusers)
  - [GET /api/Users/{id}](#get-apiusersid)
  - [POST /api/Users](#post-apiusers)
  - [POST /api/Users/change-role](#post-apiuserschange-role)
  - [PUT /api/Users/{id}](#put-apiusersid)
  - [DELETE /api/Users/{id}](#delete-apiusersid)
- [Roles](#roles)
- [Data Models](#data-models)
- [Error Handling](#error-handling)
- [Cookie Configuration](#cookie-configuration)

---

## Authentication

### POST `/api/Auth/register`

Register a new user. Automatically assigns the **"User"** role.

**Auth Required:** No

**Request Body** (`application/json`):

```json
{
  "userName": "string",       // Required
  "password": "string",       // Required
  "email": "string",          // Required
  "phoneNumber": "string",    // Required
  "address": "string",        // Optional
  "age": 0                    // Optional (defaults to 0)
}
```

> **Note:** The `role` field in `RegisterDto` is **ignored** by this endpoint. All public registrations default to `"User"`.

**Success Response** — `200 OK`:

```json
"Registered Successfully"
```

**Error Response** — `400 Bad Request`:

```json
[
  {
    "code": "DuplicateUserName",
    "description": "Username 'john' is already taken."
  },
  {
    "code": "PasswordTooShort",
    "description": "Passwords must be at least 6 characters."
  }
]
```

---

### POST `/api/Auth/login`

Login with email and password. Sets an HTTP-only authentication cookie on success.

**Auth Required:** No

**Request Body** (`application/json`):

```json
{
  "email": "string",
  "password": "string"
}
```

**Success Response** — `200 OK`:

```json
{
  "message": "Logged in successfully",
  "roles": ["User"]
}
```

> The response also sets a `.AspNetCore.Identity.Application` cookie. All subsequent requests must include this cookie.

**Error Response** — `401 Unauthorized`:

```json
"Invalid credentials"
```

---

## Users (Protected)

> **All endpoints in this controller require authentication** (valid cookie).
> Endpoints marked with 🔒 **Admin** require the `"Admin"` role.

### GET `/api/Users`

Get all users with their roles.

**Auth Required:** Yes (any authenticated user)

**Success Response** — `200 OK`:

```json
[
  {
    "id": "guid-string",
    "email": "user@example.com",
    "userName": "john",
    "address": "123 Main St",
    "phoneNumber": "03001234567",
    "age": 25,
    "role": "User"
  }
]
```

> **Note:** `role` is a single string (the first role), not an array.

---

### GET `/api/Users/{id}`

Get a single user by ID.

**Auth Required:** Yes (any authenticated user)

**URL Parameters:**

| Parameter | Type   | Description      |
|-----------|--------|------------------|
| `id`      | string | User ID (GUID)   |

**Success Response** — `200 OK`:

```json
{
  "id": "guid-string",
  "userName": "john",
  "email": "user@example.com",
  "phoneNumber": "03001234567",
  "address": "123 Main St",
  "age": 25
}
```

> **Note:** This endpoint returns the raw `ApplicationUser` object (no `role` field).

**Error Response** — `404 Not Found`

---

### POST `/api/Users` 🔒 Admin

Create a new user with a specified role. Only accessible by Admin.

**Auth Required:** Yes — **Admin role required**

**Request Body** (`application/json`):

```json
{
  "userName": "string",       // Required
  "password": "string",       // Required
  "email": "string",          // Required
  "phoneNumber": "string",    // Required
  "address": "string",        // Optional
  "age": 0,                   // Optional
  "role": "Admin"             // Optional — defaults to "User" if null
}
```

> **Note:** Unlike `/api/Auth/register`, this endpoint **uses the `role` field** to assign a role (Admin, User, etc.).

**Success Response** — `200 OK`:

```json
"User created"
```

**Error Response** — `400 Bad Request`: (same format as register errors)

**Error Response** — `401 Unauthorized` / `403 Forbidden`: If not authenticated or not Admin.

---

### POST `/api/Users/change-role` 🔒 Admin

Change a user's role. Removes all existing roles and assigns the new one.

**Auth Required:** Yes — **Admin role required**

**Query Parameters:**

| Parameter | Type   | Description               |
|-----------|--------|---------------------------|
| `userId`  | string | Target user's ID (GUID)   |
| `newRole` | string | New role name (e.g. "Admin", "User") |

**Example:** `POST /api/Users/change-role?userId=abc-123&newRole=Admin`

**Success Response** — `200 OK`:

```json
"Role updated"
```

**Error Response** — `404 Not Found`: User not found.

---

### PUT `/api/Users/{id}`

Update an existing user's profile and role.

**Auth Required:** Yes (any authenticated user)

**URL Parameters:**

| Parameter | Type   | Description      |
|-----------|--------|------------------|
| `id`      | string | User ID (GUID)   |

**Query Parameters:**

| Parameter | Type   | Description               |
|-----------|--------|---------------------------|
| `Role`    | string | Role to assign to the user |

**Request Body** (`application/json`):

```json
{
  "userName": "string",
  "email": "string",
  "phoneNumber": "string",
  "address": "string",
  "age": 0
}
```

**Success Response** — `200 OK`:

```json
"Updated"
```

**Error Response** — `404 Not Found`: User not found.

---

### DELETE `/api/Users/{id}` 🔒 Admin

Delete a user. Only accessible by Admin.

**Auth Required:** Yes — **Admin role required**

**URL Parameters:**

| Parameter | Type   | Description      |
|-----------|--------|------------------|
| `id`      | string | User ID (GUID)   |

**Success Response** — `204 No Content`

**Error Response** — `404 Not Found`: User not found.

---

## Roles

The system has the following roles (auto-seeded at startup):

| Role    | Description                               |
|---------|-------------------------------------------|
| `Admin` | Full access — can create users, delete users, change roles |
| `User`  | Default role — basic authenticated access  |

---

## Data Models

### ApplicationUser

Extends `IdentityUser` (which provides `Id`, `UserName`, `Email`, `PhoneNumber`, etc.)

| Field         | Type   | Notes                          |
|---------------|--------|--------------------------------|
| `Id`          | string | GUID, auto-generated           |
| `UserName`    | string | Unique                         |
| `Email`       | string | Unique (enforced by Identity)  |
| `PhoneNumber` | string | From IdentityUser              |
| `Address`     | string | Custom field                   |
| `Age`         | int    | Custom field                   |

### RegisterDto

| Field         | Type   | Required | Notes                     |
|---------------|--------|----------|---------------------------|
| `UserName`    | string | ✅       |                           |
| `Password`    | string | ✅       |                           |
| `Email`       | string | ✅       |                           |
| `PhoneNumber` | string | ✅       |                           |
| `Address`     | string | ❌       |                           |
| `Age`         | int    | ❌       | Defaults to 0             |
| `Role`        | string | ❌       | Only used by admin create |

### LoginDto

| Field      | Type   | Required |
|------------|--------|----------|
| `Email`    | string | ✅       |
| `Password` | string | ✅       |

---

## Error Handling

| Status Code | Meaning                              |
|-------------|--------------------------------------|
| `200`       | Success                              |
| `204`       | Success (no content — used by DELETE) |
| `400`       | Validation errors (e.g. weak password, duplicate email) |
| `401`       | Not authenticated (no valid cookie)  |
| `403`       | Forbidden (authenticated but wrong role) |
| `404`       | Resource not found                   |

---

## Cookie Configuration

| Setting           | Value                      |
|-------------------|----------------------------|
| `HttpOnly`        | `true`                     |
| `SameSite`        | `None`                     |
| `SecurePolicy`    | `Always` (HTTPS required)  |
| `ExpireTimeSpan`  | `7 days`                   |
| `SlidingExpiration`| `true`                    |

### Frontend Integration Notes

- **Fetch API:** Use `credentials: 'include'` in all requests.
- **Axios:** Set `withCredentials: true` globally or per request.
- **CORS Origin:** Currently set to `http://127.0.0.1:5503`. Update `Program.cs` if your frontend runs on a different port.
- **Content-Type:** All POST/PUT requests should use `Content-Type: application/json`.

```javascript
// Fetch example
const response = await fetch('https://localhost:7xxx/api/Auth/login', {
  method: 'POST',
  credentials: 'include',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({ email: 'user@example.com', password: 'Pass123!' })
});

// Axios example
axios.defaults.withCredentials = true;
const response = await axios.post('https://localhost:7xxx/api/Auth/login', {
  email: 'user@example.com',
  password: 'Pass123!'
});
```
