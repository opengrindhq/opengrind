## Count the employees who meet the target

Each employee can be checked on their own: do their hours reach the target? So go through the list once, and each time an employee's hours are at least the target, add one to the count. Return the count.

On the first example, `hours = [7, 7, 3, 9, 0]` with `target = 7`:

| Employee | Hours | At least 7? | Count |
|---|---|---|---|
| 0 | 7 | yes | 1 |
| 1 | 7 | yes | 2 |
| 2 | 3 | no | 2 |
| 3 | 9 | yes | 3 |
| 4 | 0 | no | 3 |

The answer is 3. The loop does one comparison per employee, so the time is O(n) and the extra space is O(1).

The comparison is "at least", so an employee who worked exactly the target counts. Stopping at the first employee who falls short would be wrong, because the list is not sorted by hours.
