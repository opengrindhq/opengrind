Each event is a list `[start, end, value]`. It covers every day from `start` to `end`, both days included, and attending it earns `value`.

You may attend at most `k` events. You can attend only one event on any day, so two events that share a day cannot both be attended. An event is attended in full. You do not have to attend `k` events.

Return the largest total value you can earn.

## Constraints

- `1 <= k <= events.length`
- `1 <= k * events.length <= 10^6`
- `events[i].length == 3`
- `1 <= start <= end <= 10^9`
- `1 <= value <= 10^6`
