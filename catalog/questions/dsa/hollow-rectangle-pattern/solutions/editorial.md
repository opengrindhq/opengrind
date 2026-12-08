## Build each row from its position

Make the rows one at a time, from top to bottom. Each row depends only on where it sits.

- The top row and the bottom row are outline, so they are all stars.
- Every other row has a star in its first column and its last column, with spaces in between.
- If the breadth is 1, the rectangle is one column wide, so every row is a single star.

On height 3 and breadth 4, the top row is `****`, the middle row is `*  *`, and the bottom row is `****`.

The output has `height * breadth` characters, so the best any method can do is write each one once. This method does exactly that, in O(height * breadth) time and space. Since the product is at most 100,000, the work is always small.

The only care needed is the breadth of 1. Without the special case, a middle row would try to put two stars in one column.
