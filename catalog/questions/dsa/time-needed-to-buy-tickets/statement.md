A queue of `n` people waits at a ticket counter. Positions run from `0` at the front to `n - 1` at the back. `tickets[i]` is how many tickets person `i` wants.

Buying one ticket takes exactly one second. After each purchase, the buyer goes to the back of the queue if they still want more tickets. A person who has all their tickets leaves the queue.

Given the array `tickets` and a position `k`, return the number of seconds that pass until the person at position `k` has bought every ticket they want.

## Constraints

- `n == tickets.length`
- `1 <= n <= 100`
- `1 <= tickets[i] <= 100`
- `0 <= k < n`
