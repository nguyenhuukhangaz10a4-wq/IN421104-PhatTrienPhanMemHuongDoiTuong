# Sơ đồ lớp sơ bộ — EduHub

```mermaid
classDiagram
    class Club {
        +Guid Id
        +string Name
        +string Description
        +DateTime CreatedAt
        +IReadOnlyList~Member~ Members
        +Create(string name, string description)$ Club
        +AddMember(Member member)
        +MemberCount() int
    }
    class Member {
        +Guid Id
        +string Name
        +string Email
        +string StudentCode
        +DateTime JoinedAt
        +MemberStatus Status
        +Create(string name, string email, string studentCode)$ Member
        +IsActive() bool
        +Deactivate()
        +ToString() string
    }
    class Event {
        +Guid Id
        +Guid ClubId
        +string Title
        +DateTime Date
        +int Capacity
        +bool IsOnline
        +Create(Guid clubId, string title, DateTime date, int capacity, bool isOnline)$ Event
        +HasCapacity(int registeredCount) bool
    }
    class Registration {
        +Guid Id
        +Guid MemberId
        +Guid EventId
        +DateTime RegisteredAt
        +string Status
        +Create(Guid memberId, Guid eventId)$ Registration
        +Confirm()
        +Cancel()
    }
    class CheckIn {
        +Guid Id
        +Guid RegistrationId
        +DateTime CheckedInAt
        +string Method
        +Create(Registration registration, string method)$ CheckIn
        +Summary() string
    }

    Club "*" -- "*" Member : có thành viên
    Club "1" --> "*" Event : tổ chức (FK: Event.ClubId)
    Member "1" --> "*" Registration : đăng ký (FK: Registration.MemberId)
    Event "1" --> "*" Registration : nhận (FK: Registration.EventId)
    Registration "1" --> "0..1" CheckIn : điểm danh (FK: CheckIn.RegistrationId)
```
