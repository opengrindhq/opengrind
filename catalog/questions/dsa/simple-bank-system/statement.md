A bank holds money in `n` accounts, numbered from 1 to `n`. The starting balance of account `i + 1` is `balance[i]`.

Build a `Bank` that handles three kinds of request. Each one returns `true` when it goes through and `false` when it is refused:

- `transfer(account1, account2, money)` moves `money` from `account1` to `account2`.
- `deposit(account, money)` adds `money` to an account.
- `withdraw(account, money)` takes `money` out of an account.

A request is refused when an account number is outside the range 1 to `n`, or when it takes money out of an account that holds less than `money`. A refused request changes nothing. A transfer from an account to itself goes through when that account holds at least `money`, and its balance stays the same. An amount of 0 is allowed.

## Constraints

- `1 <= n <= 10^5`
- `1 <= account, account1, account2 <= 10^5`
- `0 <= balance[i] <= 10^12`
- `0 <= money <= 10^12`
- At most `10^4` calls are made to each of `transfer`, `deposit` and `withdraw`.
- Every balance stays below `2^53`.
