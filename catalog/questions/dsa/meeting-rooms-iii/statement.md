There are `n` rooms, labelled 0 through `n - 1`. You are given a list of meetings. Meeting `i` is `[start_i, end_i]`: it needs a room from time `start_i`, included, up to time `end_i`, not included. Every start time is different, and the list is in no particular order.

Meetings are placed in rooms like this:

- A meeting goes to the free room with the smallest number.
- If every room is busy when a meeting is ready, the meeting waits until some room frees up. It keeps the same length it was asked for.
- When a room frees up, the waiting meeting with the earliest original start gets it.

Return the number of the room that hosts the most meetings. If several rooms tie, return the smallest of their numbers.

## Constraints

- `1 <= n <= 100`
- `1 <= meetings.length <= 10^5`
- `meetings[i].length == 2`
- `0 <= start_i < end_i <= 5 * 10^5`
- All the start times are different.
