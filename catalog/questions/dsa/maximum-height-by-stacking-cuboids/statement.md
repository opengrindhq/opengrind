You are given some rectangular boxes. Box `i` has three sides, `cuboids[i] = [w, l, h]`. A box can be turned so that any of its three sides faces up.

Stack some of the boxes one on top of another, in any order you choose. Box `a` can sit directly on box `b` when, after both are turned, each side of `a` is at most the matching side of `b`: its width at most the width of `b`, its length at most the length of `b`, and its height at most the height of `b`. A box can also sit on a box with exactly the same sides.

The height of a stack is the total of the sides that face up, one from each box. A single box is a stack too.

Return the greatest height any stack can reach.

## Constraints

- `1 <= cuboids.length <= 100`
- `cuboids[i].length == 3`
- `1 <= cuboids[i][j] <= 100`
