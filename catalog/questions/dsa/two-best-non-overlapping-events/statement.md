You are given a list `events`. Each event is `[start, end, value]`. It runs from time `start` to time `end`, both included, and attending it earns `value`.

You may attend one event, or two that do not clash. Two events clash when they share any moment. So if one event ends at time `t`, the next must start at `t + 1` or later.

Return the largest total value you can earn.

The picture shows the first example.

<figure data-figure="question"></figure>

The events can come in any order. Several events can have the same times.

## Constraints

- `2 <= events.length <= 10^5`
- `events[i].length == 3`
- `1 <= start <= end <= 10^9` for every event
- `1 <= value <= 10^6` for every event
