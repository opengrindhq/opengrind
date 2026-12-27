A row holds `n` lamps, numbered 1 to `n` from left to right. All of them start dark.

The array `bulbs` says which lamp lights on each day. On day `d`, counting from 1, lamp `bulbs[d - 1]` is switched on, and it stays on. Every lamp appears exactly once, so one lamp lights each day.

You are also given a number `k`. Two lit lamps form a match when exactly `k` lamps stand between them and all of those are still dark. With `k = 0`, the two lamps are next to each other.

<figure data-figure="question"></figure>

Return the first day on which there is a match, or `-1` if there never is one.

## Constraints

- `1 <= n == bulbs.length <= 10^5`
- `bulbs` holds each number from 1 to `n` exactly once
- `0 <= k <= n`
