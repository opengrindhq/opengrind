## Walk up each employee's managers

News spreads down several branches at once, so we can't just add up every wait. We need the minute each employee hears it, and the latest of those is the answer.

Look at one employee. They hear only after every manager above them has passed the news on, one after another. So climb from the employee to the head and add each manager's `inform_time`. The employee's own wait doesn't count, because it only starts after they hear.

The picture below climbs from each employee in turn. In the grid, the tinted cells of a row are the waits added, and they add up to the minute that employee hears.

<figure data-figure="climb"></figure>

It is correct, but look down the head's column. The same wait is added again on every climb.

With 100,000 employees in one long line, the climbs add about 5 billion waits. The time is O(n × depth), where depth is the number of managers on the longest climb. The space is O(1).

## Pass the news down from the head

An employee and their manager share almost the same climb. The manager's minute already holds every wait further up. Only one wait is missing, the manager's own:

`an employee's minute = their manager's minute + the manager's wait`

So work from the head down, and each minute takes one addition. First turn `manager` around: go through it once and give every manager a list of direct reports. Then start with the head at minute 0. Take an employee, work out when they finish passing the news on, and give that minute to each of their reports.

Employees who have a minute but haven't been taken yet wait in a queue, a line where the first in is the first out.

The picture below draws time from left to right. Each employee's reports hear in the last blue column of their row. Watch employees 1 and 2: their blue cells share columns, because they pass the news on side by side.

<figure data-figure="pass-down"></figure>

Taking employees level by level like this is called breadth-first search. A depth-first walk works too, since each minute only needs the manager's. On a long line, recursion can run out of call stack, so use a loop.

### Why it's correct

The head's minute, 0, is right. Everyone else is added when their manager is taken, so the manager's minute is known by then. The rule above then gives theirs. Each employee has one manager, so each gets exactly one minute, and it never changes.

Two near misses give wrong answers:

- **Adding every wait.** On `parallel-branches`, the test in the pictures, this gives 4 + 3 + 2 = 9. But employees 1 and 2 pass the news on during the same minutes, so the answer is 7.
- **Adding the report's wait instead of the manager's.** On `branch-with-long-leg`, this returns 9 instead of 11. It never counts the head's 2 minutes.

### Cost

Building the lists looks at each employee once, and the queue takes each employee once. That is O(n) time. The lists and the queue hold at most one entry per employee, so the space is O(n).
