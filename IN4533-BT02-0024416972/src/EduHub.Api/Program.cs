using EduHub.Api.Data;
using EduHub.Api.DTOs;
using EduHub.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<EduHubDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();


app.MapGet(
    "/api/v1/courses/{courseId:int}/registrations",
    async Task<IResult> (
        int courseId,
        EduHubDbContext db,
        CancellationToken cancellationToken
    ) =>
    {
        // Kiem tra khoa hoc co ton tai khong
        var course = await db.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == courseId,
                cancellationToken
            );

        if (course is null)
        {
            return Results.NotFound(new
            {
                message = "Course not found."
            });
        }

        // Lay danh sach phieu dang ky
        var registrations = await db.Registrations
            .AsNoTracking()
            .Where(x => x.CourseId == courseId)
            .OrderBy(x => x.Id)
            .Select(x => new
            {
                id = x.Id,
                memberId = x.MemberId,
                memberName = x.Member.FullName,
                status = x.Status,
                registeredAt = x.RegisteredAt
            })
            .ToListAsync(cancellationToken);

        // Tra ve HTTP 200
        return Results.Ok(new
        {
            courseId = course.Id,
            courseName = course.CourseName,
            registrations
        });
    }
);


app.MapPost(
    "/api/v1/courses/{courseId:int}/registrations",
    async Task<IResult> (
        int courseId,
        CreateRegistrationRequest request,
        EduHubDbContext db,
        CancellationToken cancellationToken
    ) =>
    {
        // Kiem tra du lieu dau vao
        if (courseId <= 0 || request.MemberId <= 0)
        {
            return Results.BadRequest(new
            {
                message = "Invalid courseId or memberId."
            });
        }

        // Kiem tra khoa hoc
        var course = await db.Courses
            .FirstOrDefaultAsync(
                x => x.Id == courseId,
                cancellationToken
            );

        if (course is null)
        {
            return Results.NotFound(new
            {
                message = "Course not found."
            });
        }

        // Kiem tra thanh vien
        var member = await db.Members
            .FirstOrDefaultAsync(
                x => x.Id == request.MemberId,
                cancellationToken
            );

        if (member is null)
        {
            return Results.NotFound(new
            {
                message = "Member not found."
            });
        }

        // Tao phieu dang ky
        var registration = new Registration
        {
            MemberId = request.MemberId,
            CourseId = courseId,
            Status = "pending"
        };

        db.Registrations.Add(registration);

        try
        {
            // Luu vao PostgreSQL
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException pg
                && pg.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            // Xu ly dang ky trung
            return Results.Problem(
                type: "https://api.eduhub.com/problems/duplicate-registration",
                title: "Registration already exists",
                statusCode: StatusCodes.Status409Conflict,
                detail: "This member has already registered for this course.",
                instance: $"/api/v1/courses/{courseId}/registrations",
                extensions: new Dictionary<string, object?>
                {
                    ["code"] = "DUPLICATE_REGISTRATION"
                }
            );
        }

        // Tra ve HTTP 201 Created
        var response = new
        {
            id = registration.Id,
            memberId = registration.MemberId,
            memberName = member.FullName,
            courseId = registration.CourseId,
            courseName = course.CourseName,
            status = registration.Status,
            registeredAt = registration.RegisteredAt
        };

        return Results.Created(
            $"/api/v1/registrations/{registration.Id}",
            response
        );
    }
);

app.Run();


