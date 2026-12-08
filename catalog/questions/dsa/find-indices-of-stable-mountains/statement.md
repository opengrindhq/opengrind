A row of `n` mountains stands in a line, numbered from `0`. Mountain `i` has height `height[i]`. You are also given a number `threshold`.

A mountain is stable when the mountain directly in front of it, the one with the number one less, is strictly taller than `threshold`. Mountain `0` has nothing in front of it, so it is never stable.

Return the numbers of all stable mountains, in any order. If none is stable, return an empty list.

## Constraints

- `2 <= height.length <= 100`
- `1 <= height[i] <= 100`
- `1 <= threshold <= 100`
