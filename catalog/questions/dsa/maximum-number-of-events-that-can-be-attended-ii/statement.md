Each event is a list `[start, end, value]`. It covers every day from `start` to `end`, both days included. Attending it earns `value`.

You may attend at most `k` events, and no two of them may share a day. An event that starts on the day another ends shares that day with it. An event must be attended in full.

<figure data-figure="question"></figure>

Return the largest total value you can earn. The events come in no particular order.

## Constraints

- `1 <= k <= events.length`
- `1 <= k * events.length <= 10^6`
- `events[i].length == 3`
- `1 <= start <= end <= 10^9`
- `1 <= value <= 10^6`
