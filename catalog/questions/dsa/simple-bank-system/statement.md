A bank has `n` accounts, numbered from 1 to `n`. You are given the opening balances in `balance`, where `balance[i]` is what account `i + 1` holds.

Build a class `Bank` with these members:

- `Bank(balance)` opens the bank with those balances.
- `transfer(account1, account2, money)` moves `money` from `account1` to `account2`.
- `deposit(account, money)` adds `money` to the account.
- `withdraw(account, money)` takes `money` out of the account.

Each of the three requests returns `true` when it goes through and `false` when it is refused. It is refused in two cases:

- An account number in it is not between 1 and `n`.
- It takes money out of an account that holds less than `money`.

A refused request changes no balance.

An account may transfer to itself. It must still hold at least `money`, and its balance stays the same. `money` may be 0.

The picture shows the first example: the opening balances, and the requests in the order they are made.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `0 <= account, account1, account2 <= 10^5`
- `0 <= balance[i] <= 10^12`
- `0 <= money <= 10^12`
- At most `10^4` calls are made to each of `transfer`, `deposit` and `withdraw`.
- Every balance stays below `2^53`.
