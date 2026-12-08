There are `n` rectangles on a flat plane, with every side parallel to an axis. Rectangle `i` is given by its bottom-left corner `bottom_left[i] = [a, b]` and its top-right corner `top_right[i] = [c, d]`.

Pick two or more of the rectangles. The part of the plane inside all of the picked rectangles at once is a rectangle too, and it may be empty. Find the largest square that fits inside any such shared part, and return its area.

Two rectangles that only touch along an edge or at a corner share no area, so they do not help.

Return 0 if no shared part has room for a square with a positive side.

## Constraints

- `2 <= n <= 1000`
- `1 <= bottom_left[i][0] < top_right[i][0] <= 10^7`
- `1 <= bottom_left[i][1] < top_right[i][1] <= 10^7`
- The area can be larger than a 32-bit integer can hold.
