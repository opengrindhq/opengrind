Every employee has a unique id, an importance value, and a list of the ids of their direct subordinates: the people who report straight to them. An employee reports to at most one person.

You're given `employees`, where each entry is `[id, importance, subordinates]`, and an employee `id`.

Return the total importance of that employee together with every person who reports to them, directly or through a chain of reports.

## Constraints

- `1 <= employees.length <= 2000`
- `1 <= id <= 2000`, and `id` is the id of an employee in the list.
- Every employee `id` is unique.
- `-100 <= importance <= 100`
- Every id in a subordinate list is the id of an employee in the list.
