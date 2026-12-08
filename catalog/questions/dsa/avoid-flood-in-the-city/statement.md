A country has infinitely many lakes, numbered 1, 2, 3, and so on. Every lake starts empty.

You get a list `rains` with one entry per day. Day `i` is the entry at index `i`, counting from 0.

- If `rains[i] > 0`, it rains on lake `rains[i]` on day `i`. The lake becomes full. Rain on a lake that is already full floods it, and a flood is a failure.
- If `rains[i] == 0`, the day is dry. You may dry one lake that day, which empties it. Drying a lake that is already empty changes nothing.

Build an answer list `ans` of the same length:

- On a rain day, `ans[i]` is `-1`.
- On a dry day, `ans[i]` is the positive lake number you dry. Any positive number is allowed, including one that never rains.

Return an answer that causes no flood. If several answers work, any of them is accepted. If no answer avoids a flood, return an empty list.

## Constraints

- `1 <= rains.length <= 10^5`
- `0 <= rains[i] <= 10^9`
