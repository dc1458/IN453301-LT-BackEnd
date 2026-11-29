# Bảng thiết kế cho bốn chức năng của registrations
| Chức năng | Method | URI | Mã thành công | Mã lỗi có thể gặp |
|---|---|---|---|---|

| Xem danh sách đăng ký của một khóa học | GET | `/api/v1/courses/{courseId}/registrations` | 200 OK | 404 Not Found |

| Tạo đăng ký | POST | `/api/v1/courses/{courseId}/registrations` | 201 Created | 400 Bad Request, 404 Not Found, 409 Conflict |

| Xác nhận đăng ký | PATCH | `/api/v1/registrations/{registrationId}` | 200 OK | 400 Bad Request, 404 Not Found, 409 Conflict |

| Hủy đăng ký | DELETE | `/api/v1/registrations/{registrationId}` | 204 No Content | 404 Not Found, 409 Conflict |


# JSON request và response mẫu cho chức năng tạo đăng ký
POST /api/v1/courses/2/registrations
Content-Type: application/json
    {"memberId": 3}

201 Created
    {"id": 7,
    "memberId": 3, 
    "courseId": 2, 
    "status": "pending"}

409 Conflict (application/problem+json)
    {"type": "https://eduhub.example/errors/already-registered", 
    "title": "Đã đăng ký khoá học này", 
    "status": 409, 
    "detail": "Thành viên 3 đã có phiếu đăng ký khoá học 2."}