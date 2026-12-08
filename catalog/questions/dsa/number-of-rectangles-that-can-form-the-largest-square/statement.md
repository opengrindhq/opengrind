Each rectangle is given as a pair of whole numbers, its length and its width, so `rectangles[i]` is `[length, width]`. The length and the width of any one rectangle are different.

From a rectangle you can cut a square. Its side is at most the shorter of the rectangle's two sides. Take the largest such square from each rectangle, and find the biggest side any of them can have. Return how many rectangles can cut a square with that biggest side.

## Constraints

- `1 <= rectangles.length <= 1000`
- `rectangles[i].length == 2`
- `1 <= rectangles[i][0], rectangles[i][1] <= 10^9`
- `rectangles[i][0]` and `rectangles[i][1]` are never equal.
