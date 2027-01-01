You are given a list of rectangles. Each one is a pair of positive whole numbers, its length and its width, so `rectangles[i]` is `[length, width]`. Either number can be the larger one, but they are never equal.

You can cut a square from a rectangle if its side is no longer than the length and no longer than the width. Take the largest square you can cut from each rectangle, and find the biggest side among those squares.

Return how many of the rectangles can give a square with that biggest side.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rectangles.length <= 1000`
- `rectangles[i].length == 2`
- `1 <= rectangles[i][0], rectangles[i][1] <= 10^9`
- `rectangles[i][0] != rectangles[i][1]`
