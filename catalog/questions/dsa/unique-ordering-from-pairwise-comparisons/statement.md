There are `n` people, numbered 0 to `n - 1`, all of different heights. We want to line them up from tallest to shortest.

You are given a list of relations. Each relation `[a, b]` says that person `a` is taller than person `b`.

<figure data-figure="question"></figure>

Return true if exactly one order of all `n` people fits every relation. Return false if two or more orders fit, or if none does.

No order fits when the relations contradict each other, such as 0 taller than 1 and 1 taller than 0.

## Constraints

- `1 <= n <= 100000`
- `0 <= len(relations) <= 200000`
- each relation is `[a, b]` with `0 <= a < n` and `0 <= b < n`
- relations may repeat
- `a` may equal `b`, and then no order fits
