There are `n` rectangles on a flat plane. Every side is parallel to the x axis or the y axis. Rectangle `i` is given by two corners: the bottom-left, `bottom_left[i] = [x, y]`, and the top-right, `top_right[i] = [x, y]`.

Pick two or more of the rectangles. Their shared part is the region that lies inside all of them at once. Over every possible choice, find the largest square that fits inside a shared part, and return its area. The square's sides are parallel to the axes too.

Rectangles that only touch, along an edge or at a corner, share no area. Two identical rectangles count as two. If no shared part has room for a square, return 0.

<figure data-figure="question"></figure>

In the picture, the best choice is rectangles 2 and 3, counting from 0. They share a region 3 wide and 4 tall, so the answer is 3 × 3 = 9.

## Constraints

- `2 <= n <= 1000`
- `1 <= bottom_left[i][0] < top_right[i][0] <= 10^7`
- `1 <= bottom_left[i][1] < top_right[i][1] <= 10^7`
- The area can be larger than a 32-bit integer can hold.
