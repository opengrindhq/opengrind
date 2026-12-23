There are `n` rooms, numbered 0 to `n - 1`, and a list of meetings. Meeting `[start, end]` asks for a room from time `start` up to, but not including, time `end`. So a room whose meeting ends at 3 is free at 3. The list may be in any order.

<figure data-figure="question"></figure>

Each meeting is given a room like this:

- It takes the free room with the smallest number.
- If every room is busy, it waits until one is free. It still lasts as long as it asked for, so it ends later.
- When a room becomes free, the waiting meeting with the earliest `start` goes first.

Return the number of the room that hosts the most meetings. On a tie, return the smallest of the tied numbers.

## Constraints

- `1 <= n <= 100`
- `1 <= meetings.length <= 10^5`
- `meetings[i].length == 2`
- `0 <= start < end <= 5 * 10^5`
- All the `start` times are different.
