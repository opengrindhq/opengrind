An exam hall is a grid of seats. Row 0 is the front row, and each later row sits right behind the one before it. A seat marked `.` is good and can take one student. A seat marked `#` is broken and must stay empty.

Students copy from their neighbours. So if a student sits in a seat, these four seats must stay empty:

- the seat directly to the left, in the same row
- the seat directly to the right, in the same row
- the seat diagonally in front on the left, in the row in front
- the seat diagonally in front on the right, in the row in front

The seat straight in front and the seat straight behind may be taken.

<figure data-figure="question"></figure>

Return the largest number of students that can sit in the hall. If every seat is broken, return 0.

## Constraints

- `1 <= m <= 8`, where `m` is the number of rows.
- `1 <= n <= 8`, where `n` is the number of seats in each row.
- Each entry of `seats` is `.` or `#`.
