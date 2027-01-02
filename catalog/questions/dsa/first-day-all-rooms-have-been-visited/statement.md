There are `n` rooms, numbered from 0 to `n - 1`. You visit exactly one room each day. Days are numbered from 0, and on day 0 you visit room 0.

<figure data-figure="question"></figure>

Say you are in room `i` today. Count all your visits to room `i` so far, today's included:

- If the count is odd, tomorrow you visit room `next_visit[i]`. That is room `i` itself or a room with a lower number.
- If the count is even, tomorrow you visit room `(i + 1) mod n`.

Return the first day by which you have visited every room. That day can be huge, so return it modulo `10^9 + 7`.

## Constraints

- `2 <= next_visit.length <= 10^5`
- `0 <= next_visit[i] <= i` for every index `i`
