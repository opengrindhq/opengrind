## Keep the balances in a list

Each request is one small sum. What's hard is refusing one cleanly: a transfer touches two accounts, and it can fail because of either one.

Start with where a balance lives. Suppose each account were stored as a pair of number and balance, in no order. Every request would search the pairs, up to 100,000 of them.

That search isn't needed. The accounts are numbered 1 to `n` with no gaps, so the number itself says where to look. Keep the balances in a list, and account 1 is at position 0, account 2 at position 1, and so on. The balance of any account is at position `account - 1`.

Now the order of work inside a request. **Do every check first, and change balances only when all of them pass.** For a transfer, that means three checks:

1. The paying account exists.
2. The receiving account exists.
3. The paying account holds at least `money`.

A withdrawal checks that its one account exists and holds enough. A deposit only checks that its account exists.

The picture below plays the third example. Compare the two rows of balances at each call. When a call is refused, they are the same.

<figure data-figure="check-then-change"></figure>

### Why it's correct

By the time a balance changes, nothing can fail any more. So a request either makes all of its changes or none of them. That is exactly what the question asks of a refused request.

A transfer to the same account needs no special case. The money is taken out of one position and then added back to it, so the balance ends where it began.

### What goes wrong if you take the money first

It is tempting to take the money out as soon as the first account can cover it, and then look for the second account. The next picture runs the same calls that way. Watch account 4.

<figure data-figure="money-lost"></figure>

The transfer returned the right answer, `false`, and still broke the bank. The damage only shows later, when a withdrawal that should go through is refused. The test `accounts-out-of-range` catches the same slip.

Three smaller slips:

- **Asking for more than enough.** An account that holds 30 can pay out 30. Refuse only when the balance is less than `money`. The test `exact-withdraw` checks this.
- **Forgetting account 0.** It is below the range, and position `-1` is not an account. In some languages it even reads the last one. `accounts-out-of-range` starts with a deposit to account 0.
- **Working out both new balances before writing either.** When both accounts are the same, the second write covers the first, and the account gains `money`. In the third example, account 3 would grow from 20 to 35.

### Cost

Each request makes at most three checks and two updates, however many accounts there are. That is O(1) time per call. The list holds one number per account, so it takes O(n) space, and copying it at the start takes O(n) time.

Balances go up to 10^12 and beyond, which is too large for a 32-bit integer. Use a 64-bit type in C++ and Java.
