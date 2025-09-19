# CommDating API

This is an API for managing a dating platform focused exclusively on communists (and not for non-communists with questionable sexual interests involving the former).

It supports full CRUD operations (Create, Read, Update, Delete) and more.

---

## Base URL

https://localhost:5051/api/users


> The API uses `HTTPS`, and all routes are prefixed with `/api/users`.

---

## 📖 Endpoints

### 🔍 GET `/api/users`

Returns a list of all users.

#### ✅ Response: `200 OK`
#### ❌ Errors:
- `404 Not Found` – no users available
- `401 Unauthorized` – user is not logged in

#### 📦 Example Response:
```json
  {
    "id": 1,
    "username": "GenericUser",
    "age": 30,
    "description": "A generic user profile for testing purposes",
    "communismLevel": 1,
    "communismType": "Marxism"
  }
```

### Constraints:
No request body
Requires authentication


### GET /api/users/{id}
Returns a single user by ID.

#### ✅ Response: `200 OK`
#### ❌ Errors:
- `404 Not Found` – no users available
- `401 Unauthorized` – not logged in, not matched, or lacks AdminRole

### Example Response:
```json
{
  "id": 1,
  "username": "GenericUser",
  "age": 30,
  "description": "A generic user profile for testing purposes",
  "communismLevel": 1,
  "communismType": "Marxism"
}
```

### Constraints:
id (int) required in URL
No request body
Requires authentication and either matching ID or AdminRole


### POST /api/users
Registers a new user.

## Register
### RequestBody:
```json
{
  "username": "GenericUser",
  "email": "unique@example.com",
  "password": "hashedpassword",
  "birthdate": "2000-07-08",
  "communismLevel": 1,
  "communismType": "Marxism"
}
```

### Response:
Success: `201 Created`
Error: `400 Bad Request`

### Constraints:
| Field            | Type    | Required      | Note                                        |
|------------------|---------|---------------|---------------------------------------------|
| `username`       | string  | ✅            | Unique, at least 2 characters               |
| `email`          | string  | ✅            | Unique, valid email format                  |
| `password`       | string  | ✅            | Hashed                                      |
| `age`            | int     | ✅            | ≥ 18                                        |
| `communismLevel` | int     | ✅            | From 0 to 5                                 |
| `communismType`  | string  | ❌            | Required only if `communismLevel > 0`       |

### POST /api/users/login
Logs in a user.

## Login
### RequestBody:
```json
{
  "username": "GenericUser",
  "password": "hashedPassword"
}
```

### Response:
Success: `200 OK`
Error: `400 Bad Request`


### PUT /api/users/{id}
### RequestBody:
```json
{
  "requestId": 1,
  "id": 1,
  "username": "UpdatedUser",
  "email": "updated@example.com",
  "password": "hashedpassword",
  "age": 31,
  "description": "Updated description",
  "communismLevel": 2,
  "communismType": "Leninism"
}
```

### Response:
Success: `200 OK`
Error: `400 Bad Request`
Error `401 Unauthorized`: not logged in, wrong user, or lacks AdminRole
Error `404 Not Found`: user not found

### Constraints:
### Constraints:
| Field            | Type    | Required      | Note                                        |
|------------------|---------|---------------|---------------------------------------------|
| `requestId`      | int     | ✅            |                                             |
| `Id`             | int     | ✅            |                                             |
| `username`       | string  | ❌            | Unique                                      |
| `email`          | string  | ❌            | Unique, valid email format                  |
| `password`       | string  | ✅            | Hashed for double confirmation              |
| `age`            | int     | ❌            | ≥ 18                                        |
| `communismLevel` | int     | ❌            | From 0 to 5                                 |
| `description`    | string  | ❌            |                                             |
| `communismType`  | string  | ❌            | Required only if `communismLevel > 0`       |


### DELETE /api/users/{id}
Deletes a user account.

### RequestBody:
```json
{
  "requestId": 1,
  "id": 1
}
```

### Response:
Success: `204 No Content`
Error: `404 Not Found`
Error `401 Unauthorized`:  not logged in, wrong user, or lacks AdminRole 

### Constraints:
requestId (int) required
id (int) required (target)
Requires authentication and either matching ID or AdminRole


### Authentication Requirements
All endpoints except POST /api/users require:

Being logged in
And either: The user themselves (matching requestId), or Having AdminRole