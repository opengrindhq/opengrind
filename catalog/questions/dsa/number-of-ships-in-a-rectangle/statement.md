Ships sit on integer points of a plane, with at most one ship on any point. You can't see them. The `sea` object has one method:

- `hasShips(topRight, bottomLeft)` takes the two corners of a rectangle, each given as `[x, y]`. It returns true if at least one ship lies inside that rectangle or on its edge, and false otherwise. In Python it is `has_ships`.

You are given a rectangle by its corners `top_right` and `bottom_left`. Return how many ships lie inside it or on its edge. There are at most 10. Ships outside it do not count.

You may call `hasShips` at most 400 times. In each call, `topRight` can't be to the left of `bottomLeft` or below it.

<figure data-figure="question"></figure>

## Constraints

- `0 <= bottom_left[0] <= top_right[0] <= 1000`
- `0 <= bottom_left[1] <= top_right[1] <= 1000`
- `top_right` and `bottom_left` are different points.
- No two ships share a point.
- There are between 0 and 10 ships in the rectangle.
