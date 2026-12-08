There are n people, numbered 0 to n-1, and we want to order them by height from tallest to shortest.

You are given a list of relations. Each relation `[a, b]` says that person `a` is taller than person `b`.

Decide whether the relations fix the order completely: exactly one order from tallest to shortest must fit all of them. Return true if so. Return false if two or more orders fit, or if no order fits at all (for example, when the relations contradict each other by forming a loop).

## Constraints

- `1 <= n <= 100000`
- `0 <= len(relations) <= 200000`
- each relation is `[a, b]` with `0 <= a < n` and `0 <= b < n`
- relations may repeat, and `a` may equal `b`
