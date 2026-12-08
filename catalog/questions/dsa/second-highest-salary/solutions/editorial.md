## Track the top two in one pass

Walk the employees once, keeping two running values: the highest salary seen so far, and the highest salary strictly below it. Each value keeps the name of the earliest employee who earns it.

When an employee earns more than the current top, the old top drops into second place and the new employee takes the top. When an employee earns less than the top but more than the second place, they take the second place. An employee who matches the top is ignored, so a tie at the top never fills second place. An employee who matches the second place is also ignored, so the earliest name stays.

It is correct because at every point the two stored values are the top two distinct salaries seen so far. When the pass ends, they hold the answer. If the second value never gets set, there is no second-highest salary, and the answer is an empty string.

Time is `O(n)` and space is `O(1)`: one pass, and only two salaries and two names are stored.

Walkthrough on Example 1, with names Ana, Ben, Cy and Dee and salaries 5000, 7000, 6000 and 7000:

| Employee | Salary | Top | Second place |
|---|---|---|---|
| Ana | 5000 | Ana 5000 | none |
| Ben | 7000 | Ben 7000 | Ana 5000 |
| Cy | 6000 | Ben 7000 | Cy 6000 |
| Dee | 7000 | Ben 7000 | Cy 6000 |

Dee ties the top, so nothing changes. The answer is Cy. Sorting the list and reading the second row would give one of the tied top earners (Ben or Dee) instead, because the tie takes that row.
