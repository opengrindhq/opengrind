Mountains stand in a line, numbered from `0`. Mountain `i` has height `height[i]`. You are also given an integer `threshold`.

The mountain directly in front of mountain `i` is mountain `i - 1`. Mountain `i` is **stable** when the one directly in front of it is strictly taller than `threshold`. Mountain `0` has nothing in front of it, so it is never stable.

Return the numbers of all the stable mountains, in any order. If none is stable, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `2 <= height.length <= 100`
- `1 <= height[i] <= 100`
- `1 <= threshold <= 100`
- Heights can repeat.
