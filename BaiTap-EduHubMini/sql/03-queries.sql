-- Truy vấn họ tên thành viên và khóa học theo họ tên từ A-Z 
SELECT
    m.full_name,
    c.course_name
FROM registrations r

INNER JOIN members m
    ON r.member_id = m.id
	
INNER JOIN courses c
    ON r.course_id = c.id
	
WHERE r.status = 'confirmed'
ORDER BY m.full_name ASC;


-- Truy vấn số phiếu đăng ký của từng khoá học, kể cả khoá chưa có phiếu nào
SELECT
    c.id,
    c.course_name,
    COUNT(r.id) AS total_registrations
FROM courses c
LEFT JOIN registrations r
    ON c.id = r.course_id
GROUP BY c.id, c.course_name
ORDER BY c.id ASC;


-- Truy vấn các thành viên chưa đăng ký khoá nào
SELECT
    m.id,
    m.full_name
FROM members m
WHERE NOT EXISTS (
    SELECT 1	
    FROM registrations r
    WHERE r.member_id = m.id
)
ORDER BY m.id ASC;