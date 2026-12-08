You are given a list of events. Each event is `[start, end, value]`: it runs from time `start` to time `end`, both included, and attending it earns `value`.

You may attend at most two events. Two events clash when they share any moment in time. You can attend both only when the second one starts after the first one has finished: if an event ends at time `t`, the next one must start at time `t + 1` or later.

Return the largest total value you can earn. Attending a single event on its own is allowed.

## Constraints

- `2 <= events.length <= 10^5`
- `events[i].length == 3`
- `1 <= start_i <= end_i <= 10^9`
- `1 <= value_i <= 10^6`
