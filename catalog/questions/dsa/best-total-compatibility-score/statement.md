A short survey has `n` yes-or-no questions. Each answer is `0` for no or `1` for yes.

There are `m` students and `m` mentors. Student `i` gave the answers in `students[i]`, and mentor `j` gave the answers in `mentors[j]`.

Every student is paired with exactly one mentor, and every mentor is paired with exactly one student. The score of a pair is the number of questions on which the student's answer and the mentor's answer are the same.

Return the largest total score that any full pairing can reach.

The picture shows the third example. `S0` is student 0 and `M0` is mentor 0.

<figure data-figure="question"></figure>

## Constraints

- `students.length == mentors.length`
- `1 <= students.length <= 8`
- `1 <= students[i].length <= 8`, and every row of both arrays has the same length
- Every answer is `0` or `1`.
