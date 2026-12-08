A line has `n + 1` people, numbered from 0 at the front to `n` at the back. You stand at the back, at position `n`, and want to move forward.

To swap places with a person in front of you, numbered `i` from 0 to `n - 1`, you pay that person `cost[i]`. A person who is behind you can swap places with you for free.

For each position `i` from 0 to `n - 1`, find the least total you must pay to be standing at position `i`. Return these least totals as an array of length `n`, in the order of `i`.

## Constraints

- `1 <= n == cost.length <= 100`
- `1 <= cost[i] <= 100`
