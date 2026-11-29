-- Them 4 thanh vien
INSERT INTO members (full_name, email) 
VALUES
	('Le Thi An', 'an@gmail.com'),
    ('Tran Thi Binh', 'binh@gmail.com'),
    ('Le Van Cuong', 'cuong@gmail.com'),
    ('Pham Thi Dung', 'dung@gmail.com');


-- Them 3 khoa hoc
INSERT INTO courses (course_name, capacity)
VALUES
    ('Lap trinh BackEnd', 40),
    ('Lap trinh FrontEnd', 40),
    ('Phat Trien Phan Mem OOP', 60);


-- Them 6 phieu dang ky
INSERT INTO registrations (member_id, course_id, status)
VALUES
    (1, 1, 'confirmed'),
    (1, 2, 'pending'),
    (2, 1, 'confirmed'),
    (2, 3, 'cancelled'),
    (3, 2, 'confirmed'),
    (3, 3, 'pending');