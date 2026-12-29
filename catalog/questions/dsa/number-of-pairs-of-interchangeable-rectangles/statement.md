You are given a list of rectangles. `rectangles[i]` is `[width, height]`, two whole numbers.

Two rectangles are interchangeable when width divided by height is exactly the same for both. A rectangle can't be turned, so 2 by 3 and 3 by 2 are not interchangeable.

<figure data-figure="question"></figure>

Return how many pairs of positions `(i, j)`, with `i < j`, hold interchangeable rectangles. One rectangle can be in many pairs, and the same rectangle can appear more than once. If there are no such pairs, return 0.

## Constraints

- `1 <= rectangles.length <= 100,000`
- `rectangles[i].length == 2`
- `1 <= rectangles[i][0], rectangles[i][1] <= 100,000`
