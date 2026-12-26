You are given two positive integers `n` and `k`.

Build a series of integers. Start by writing `n`. Then keep subtracting `k` from the last value you wrote, writing each new value, until you write a value that is zero or negative. That value is the bottom of the series, and it is included.

Then climb back up. Keep adding `k` to the last value you wrote, writing each new value, until you write `n` again.

<figure data-figure="question"></figure>

Return the whole series as a list of integers, in the order you wrote them. Do not use any loops. (The tests check only the returned list, not how you built it.)

## Constraints

- `1 <= n <= 3000`
- `1 <= k <= n`
