A row holds `n` lamps, numbered 1 to `n` from left to right. All of them start dark.

The array `bulbs` gives the schedule: on day `d`, counting from 1, the lamp at position `bulbs[d - 1]` is switched on. Every position appears exactly once, so one lamp lights each day.

Given `k`, return the earliest day on which two lit lamps have exactly `k` lamps strictly between them, and all of those `k` lamps are still dark on that day. Return `-1` if that never happens.

## Constraints

- `1 <= n == bulbs.length <= 10^5`
- `bulbs` is a permutation of the numbers 1 to `n`
- `0 <= k <= n`