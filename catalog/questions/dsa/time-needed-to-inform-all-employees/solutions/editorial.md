## Walk up each employee's managers

An employee hears the news only after every manager above them has passed it on. So for each employee, add up `inform_time` for each manager from their direct manager up to the head. The largest total is the answer.

This is correct, but a line of 100,000 employees makes it do about five billion steps. Each employee walks up to the head on their own, so the same managers' times are added again and again. It is O(n * depth) time and O(1) space.

## Pass the news down from the head

Each employee hears the news once, from their direct manager. So start at the head at minute 0. When an employee hears the news at some minute, they pass it on at that minute plus their own `inform_time`, and every direct report hears it then. Walk down the tree with a queue, and keep the latest hearing time seen.

On the first example, `head_id = 1`:

| Employee | Hears at minute | Why |
|---|---|---|
| 1 | 0 | The head starts it. |
| 0 | 6 | Manager 1 passes it on after 6. |
| 2 | 6 | Manager 1 passes it on after 6. |
| 3 | 8 | Manager 0 passes it on after 2 more. |

The latest is 8, so the answer is 8. Each employee is handled once, so this is O(n) time and O(n) space.
