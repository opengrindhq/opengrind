There are `n` rooms, numbered from 0 to `n - 1`. Each day you visit exactly one room. Days are numbered from 0.

On day 0 you visit room 0. After that, where you go depends on the room `i` you are in and how many times you have been in that room so far, counting today's visit:

- If that count is odd, the next day you visit room `next_visit[i]`. That room is `i` or a room with a lower number.
- If that count is even, the next day you visit room `(i + 1) mod n`.

Return the first day on which you have been in every room. The count can grow huge, so give the result modulo `10^9 + 7`.

## Constraints

- `2 <= next_visit.length <= 10^5`
- `0 <= next_visit[i] <= i` for every index `i`
