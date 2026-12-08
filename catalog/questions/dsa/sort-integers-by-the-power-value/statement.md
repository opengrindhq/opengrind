The power of a whole number is the number of steps it takes to reach `1` by repeating one rule: an even number is halved, and an odd number becomes three times itself plus one. The power of `1` is `0`. Every number in the allowed range is known to reach `1`.

You are given three integers `lo`, `hi` and `k`. Take every whole number from `lo` to `hi`, both included, and sort them by power, smallest power first. Two numbers with the same power are placed in order of value, smallest first.

Return the number at position `k` in that sorted list. Positions start at `1`.

## Constraints

- `1 <= lo <= hi <= 1000`
- `1 <= k <= hi - lo + 1`
