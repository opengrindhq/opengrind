Ships sit on integer points of a plane, with at most one ship on any point. You cannot see them. The `sea` object has one method:

- `hasShips(topRight, bottomLeft)` takes two corners, each given as `[x, y]`. It returns true if at least one ship lies inside the rectangle with those corners, or on its edge. Otherwise it returns false.

Count the ships inside the rectangle with corners `bottom_left` and `top_right`. A ship on the edge counts. Ships outside the rectangle do not count. There are at most 10 ships inside it.

`hasShips` may be called at most 400 times.

## Constraints

- `0 <= bottom_left[0] <= top_right[0] <= 1000`
- `0 <= bottom_left[1] <= top_right[1] <= 1000`
- `top_right` and `bottom_left` are different points.
- Each ship is at an integer point, and no two ships share a point.
- There are at most 10 ships inside the rectangle.
- `hasShips` is called at most 400 times.
