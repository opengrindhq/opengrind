An exam hall is a grid of seats with `m` rows and `n` columns. The first row of the grid is the front row. A seat marked `.` is good and can take a student. A seat marked `#` is broken and must stay empty.

Students copy from their neighbours, so a student may not have another student in any of these spots:

- the seat directly to the left, in the same row
- the seat directly to the right, in the same row
- the seat diagonally in front on the left, in the row in front
- the seat diagonally in front on the right, in the row in front

The seat directly in front and the seat directly behind do not matter.

Return the largest number of students that can sit in the hall without any copying being possible.

## Constraints

- `1 <= m <= 8`
- `1 <= n <= 8`
- `seats` has `m` rows, and every row has `n` entries.
- Each entry is `.` (a good seat) or `#` (a broken seat).
