## Try every cell

Try each cell of the grid as the meeting point. For each one, add up the distance from every friend to it, and keep the smallest total. This is correct, since every possible meeting point is checked.

But a 200 by 200 grid has 40,000 cells, and a full grid has 40,000 friends. Each cell then needs 40,000 distance sums, which is far too many. Time is O(m n k), where k is the number of friends, and space is O(k) for the list of homes.

## Meet at the median row and column

The distance between two cells is the row difference plus the column difference. So the total splits into two separate sums: one over rows and one over columns. You can pick the meeting row and the meeting column one at a time.

For a list of numbers, the total distance to a point is smallest at the median. So collect the rows of all friends in order, and the columns in order. Take the median of each list, and add up the distances to it.

Take the grid `1 0 1 / 0 0 0 / 0 1 0`. The friends are at (0, 0), (0, 2) and (2, 1).

- Rows, in order: 0, 0, 2. The median is 0, so the rows cost 0 + 0 + 2 = 2.
- Columns, in order: 0, 1, 2. The median is 1, so the columns cost 1 + 0 + 1 = 2.

The total is 4, at the empty cell in the top row, middle column.

Time is O(m n): one scan for rows and one for columns, which also produce each list already sorted. Space is O(k) for the two lists.

<figure data-figure="every-cell"></figure>
<figure data-figure="slide"></figure>
<figure data-figure="in-order"></figure>
<figure data-figure="meet"></figure>
