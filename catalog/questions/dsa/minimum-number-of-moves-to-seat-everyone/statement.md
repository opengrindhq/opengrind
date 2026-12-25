A hall has `n` seats and `n` students, all on one straight line. Spots on the line are numbered. `seats[i]` is the spot of a seat, and `students[j]` is the spot where a student stands. Neither list is in any particular order.

In one move, a student steps to the next spot on the left or on the right. Students can pass each other and walk past seats.

Several seats may share a spot, and several students may start on the same spot. Each seat holds one student.

Return the fewest moves, added up over all the students, that put every student in a seat of their own.

<figure data-figure="question"></figure>

## Constraints

- `n == seats.length == students.length`
- `1 <= n <= 100`
- `1 <= seats[i], students[j] <= 100`
