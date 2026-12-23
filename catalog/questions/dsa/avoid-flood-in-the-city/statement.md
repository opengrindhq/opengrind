There are many lakes, numbered 1, 2, 3 and so on. Every lake starts empty.

You are given a list of integers `rains`, with one entry per day. Day `i` is the entry at index `i`, counting from 0.

- If `rains[i] > 0`, it rains on lake `rains[i]` that day. An empty lake becomes full. A lake that is already full floods.
- If `rains[i] == 0`, the day is dry, and you choose one lake to dry. A full lake becomes empty. Drying an empty lake changes nothing.

<figure data-figure="question"></figure>

Return a list `ans` of the same length that causes no flood:

- On a rain day, `ans[i]` is `-1`.
- On a dry day, `ans[i]` is the number of the lake you dry. Any positive integer is allowed, even a lake that never gets rain.

If several answers work, return any of them. If every choice leads to a flood, return an empty list.

## Constraints

- `1 <= rains.length <= 10^5`
- `0 <= rains[i] <= 10^9`
