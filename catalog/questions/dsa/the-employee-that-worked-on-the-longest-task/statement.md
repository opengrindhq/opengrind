A team has `n` employees, with ids from `0` to `n - 1`. They work on tasks one after another, and only one task runs at a time.

`logs` lists the tasks in time order. The entry `[employee, finish]` means that this employee worked on the next task and finished it at time `finish`.

The first task starts at time 0. Every later task starts at the moment the one before it ends. So a task's length is its finish time minus the finish time of the task before it, or minus 0 for the first task.

<figure data-figure="question"></figure>

Return the id of the employee who worked on the longest task. If several tasks share the longest length, return the smallest id among the employees who worked on them. An employee can appear more than once, and each task is measured on its own.

## Constraints

- `2 <= n <= 500`
- `1 <= logs.length <= 500`
- Each entry in `logs` has exactly two numbers.
- `0 <= employee <= n - 1`
- `1 <= finish <= 500`
- Two entries in a row never name the same employee.
- The finish times strictly increase from one entry to the next.
