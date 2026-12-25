A cafeteria serves two kinds of sandwich, type `0` and type `1`. The sandwiches are stacked, and the first item in `sandwiches` is the top of the stack.

Students stand in a line. Each student wants one kind, given in `students`, where the first item is the student at the front. There are as many sandwiches as students.

Repeat these steps:

- If the student at the front wants the sandwich on top, they take it and leave the line.
- Otherwise they move to the back of the line, and the sandwich stays on top.

Stop when no student in the line wants the sandwich on top, or when the line is empty. Return how many students are still in the line.

<figure data-figure="question"></figure>

## Constraints

- `1 <= students.length, sandwiches.length <= 100`
- `students.length == sandwiches.length`
- Each `students[i]` and each `sandwiches[i]` is `0` or `1`.
