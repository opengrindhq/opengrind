There are `N` people, numbered from `0` to `N - 1`. In the grid `money`, the value `money[i][j]` is the amount person `i` owes person `j`. Two people may owe each other at the same time.

<figure data-figure="question"></figure>

You plan a set of payments. Any person may pay any other person, in any amount, even if they owe that person nothing. The plan settles every debt when each person ends up with the same amount of money as if every debt in the grid had been paid in full.

Return the smallest possible total of all the payment amounts. If nothing has to be paid, return `0`.

## Constraints

- `1 <= N <= 100`, and `money` has `N` rows of `N` values each
- `0 <= money[i][j] <= 10^5`
- `money[i][i]` is `0`
