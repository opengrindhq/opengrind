You're given a company's `employees`. Each employee has a unique id, an importance, and a list of the ids of their direct subordinates: the people who report straight to them. Everyone reports to at most one person, and reports never loop back.

You're also given the `id` of one employee. Return the total importance of that employee and of everyone who reports to them, directly or through other people.

In the tests, each employee is written as `[id, importance, subordinates]`. The list can be in any order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= employees.length <= 2000`
- `1 <= employee.id <= 2000`, and every id is unique.
- `-100 <= employee.importance <= 100`
- `id` and every id in a list of subordinates belong to an employee in `employees`.
