An event runs from time 0 to time `eventTime`. You get two arrays, `startTime` and `endTime`, each of length `n`. Meeting `i` runs from `startTime[i]` to `endTime[i]`. The meetings do not overlap, and they are listed in time order.

You may move at most one meeting to a new start time. Its length stays the same. After the move, every meeting must stay inside the event, and no two meetings may overlap. The meetings may end up in a different order.

Return the longest continuous period of free time in the event that you can get after the best move. Leaving every meeting where it is also counts.

## Constraints

- `1 <= eventTime <= 10^9`
- `2 <= n <= 10^5`
- `n == startTime.length == endTime.length`
- `0 <= startTime[i] < endTime[i] <= eventTime`
- `endTime[i] <= startTime[i + 1]`
