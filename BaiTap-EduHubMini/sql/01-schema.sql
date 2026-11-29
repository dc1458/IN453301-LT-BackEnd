CREATE TABLE members (
	id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	full_name VARCHAR(100) NOT NULL,
	email VARCHAR(150) NOT NULL UNIQUE,
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE courses (
	id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	course_name VARCHAR(150) NOT NULL,
	capacity int NOT NULL CHECK (capacity > 0),
	created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE registrations (
	id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	member_id INT NOT NULL,
	course_id INT NOT NULL,
	status VARCHAR(20) NOT NULL DEFAULT 'pending',
	registered_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

	CONSTRAINT fk_registration_members
	FOREIGN KEY (member_id)
	REFERENCES members(id),

	CONSTRAINT fk_registration_courses
	FOREIGN KEY (course_id)
	REFERENCES courses(id),

	-- Moi thanh vien chi duoc dang ky mot khoa hoc mot lan
	CONSTRAINT uq_member_course
	UNIQUE (member_id, course_id),

	-- Chi chap nhan 3 trang thai
	CONSTRAINT chk_registration_status
	CHECK (status IN ('pending', 'confirmed', 'cancelled'))
);