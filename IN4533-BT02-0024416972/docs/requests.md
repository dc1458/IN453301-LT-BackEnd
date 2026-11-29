
## 1. Cấu hình chung

**Base URL:**

```text
http://localhost:5000
```

**API Version:** `v1`

**Content-Type:**

```text
application/json
```

---

## 2. Xem danh sách đăng ký của một khóa học

**Chức năng:** Lấy danh sách tất cả phiếu đăng ký thuộc một khóa học.

**HTTP Method:** `GET`

**Endpoint:**

```http
GET /api/v1/courses/{courseId}/registrations
``` 

**CURL Command:**

```bash
curl -i -X GET "http://localhost:5000/api/v1/courses/2/registrations" \
  -H "Accept: application/json"
```

**Expected Status Code:**

```text
200 OK
```

---

## 3. Tạo đăng ký mới

**Chức năng:** Tạo phiếu đăng ký cho thành viên vào một khóa học.

**HTTP Method:** `POST`

**Endpoint:**

```http
POST /api/v1/courses/{courseId}/registrations
```

**CURL Command:**

```bash
curl -i -X POST "http://localhost:5000/api/v1/courses/2/registrations" \
  -H "Content-Type: application/json" \
  -H "Accept: application/json" \
  -d '{
    "memberId": 1
  }'
```

**Expected Status Code:**

```text
201 Created
```

---

## 4. Xác nhận đăng ký

**Chức năng:** Chuyển trạng thái phiếu đăng ký từ `pending` sang `confirmed`.

**HTTP Method:** `PATCH`

**Endpoint:**

```http
PATCH /api/v1/registrations/{registrationId}
```

**CURL Command:**

```bash
curl -i -X PATCH "http://localhost:5000/api/v1/registrations/7" \
  -H "Content-Type: application/json" \
  -H "Accept: application/json" \
  -d '{
    "status": "confirmed"
  }'
```

**Expected Status Code:**

```text
200 OK
```

---

## 5. Hủy đăng ký

**Chức năng:** Chuyển trạng thái phiếu đăng ký sang `cancelled`, không xóa bản ghi khỏi database.

**HTTP Method:** `PATCH`

**Endpoint:**

```http
PATCH /api/v1/registrations/{registrationId}
```

**CURL Command:**

```bash
curl -i -X PATCH "http://localhost:5000/api/v1/registrations/7" \
  -H "Content-Type: application/json" \
  -H "Accept: application/json" \
  -d '{
    "status": "cancelled"
  }'
```

**Expected Status Code:**
```text
200 OK
```