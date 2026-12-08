There are some heaps of fruit. Entry `i` of `piles` says how many fruits heap `i` holds.

A worker eats at a steady rate of `s` fruits per hour. Each hour the worker chooses one heap and eats up to `s` fruits from it. If that heap has fewer than `s` fruits left, the worker finishes it and cannot start another heap in the same hour.

The worker must clear every heap within `h` hours. Return the smallest whole-number rate `s` that makes this possible.

## Constraints

- `1 <= piles.length <= 10^4`
- `piles.length <= h <= 10^9`
- `1 <= piles[i] <= 10^9`
