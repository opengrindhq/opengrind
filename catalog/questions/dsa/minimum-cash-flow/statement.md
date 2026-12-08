Person numbers run from 0 to N minus 1. The grid money has N rows and N columns, and money[i][j] is the amount person i owes person j.

Any person can pay any other person, in any amount. For each person, their position is the total others owe them minus the total they owe others. The debts are settled when, after all payments are added together, each person's money received minus money paid equals their position. The payments need not match the original debts. Return the smallest possible total of all the payment amounts.

## Constraints

- `1 <= N <= 100`, and money has N rows of N values each
- `0 <= money[i][j] <= 10^5`
- `money[i][i]` is `0`
