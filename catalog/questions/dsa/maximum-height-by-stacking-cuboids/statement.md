You are given some rectangular boxes. Box `i` has three sides, `cuboids[i] = [w, l, h]`: its width, its length and its height as it stands now. You may turn any box, so that any of its three sides becomes the width, the length or the height.

The picture below shows the boxes of the first example.

<figure data-figure="question"></figure>

Stack some of the boxes one on top of another, in any order. Box `a` can sit directly on box `b` when, after both are turned, all three hold:

- the width of `a` is at most the width of `b`
- the length of `a` is at most the length of `b`
- the height of `a` is at most the height of `b`

Two boxes with the same sides can sit on each other. Each box is used at most once, and you may leave boxes out.

The height of a stack is the sum of the heights of its boxes, as they are turned. A single box is a stack too.

Return the greatest height any stack can reach.

## Constraints

- `1 <= cuboids.length <= 100`
- `cuboids[i].length == 3`
- `1 <= cuboids[i][j] <= 100`
