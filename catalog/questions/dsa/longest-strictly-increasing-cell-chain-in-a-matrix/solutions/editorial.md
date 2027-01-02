## Search from every cell and remember

A jump can land anywhere in a row or column, so each cell has many next cells. The largest next value isn't always the best one, and neither is the smallest.

So ask one question of every cell: how long is the longest chain that starts here? It is one plus the longest chain from any cell you can jump to. If there is nowhere to jump, it is 1.

To answer for one cell, we first answer for the larger cells it can reach. Every jump goes up, so the search never comes back to a cell that is still waiting. We keep each answer, so no cell is worked out twice. Recursion that keeps its answers like this is called memoization.

The picture below runs it on the fourth example. Watch the orange cells: whenever a cell is worked out, all of them already have a length.

<figure data-figure="search"></figure>

It is correct, but each cell looks along its whole row and column to find its jumps. That is O(mn(m + n)) time. With 100,000 cells in one row, it is 10 billion looks. The lengths take O(mn) space, and the calls still waiting hold their lists of jumps as well.

## Work from the largest value down, with a best chain for each row and column

Look again at what a cell takes from all those orange cells. It uses a single number: the longest chain among them.

Suppose we visit the cells from the largest value to the smallest. When we reach a cell, every larger cell is finished, and no smaller cell has started. So the finished cells in its row are exactly the ones it can jump to there. The same goes for its column.

That means one number for each row and one for each column is enough: the longest chain from any finished cell in it. A cell's length is one plus the larger of its two numbers. Nothing is scanned.

In the picture below, those numbers stand beside the rows and under the columns, marked best. Watch the two 4s and the two 2s.

<figure data-figure="by-value"></figure>

### Equal values

The second 4 shares a column with the first, but it can't jump there, because the value must go up. If the first 4 had put its length into the column's best at once, the second would have built on it.

So we treat equal values as one group. First work out the length of every cell in the group. Only then put those lengths into the row and column bests. Without this, the fourth example gives 5 instead of 4, and the single row `[2, 2, 5]` gives 3 instead of 2.

### Why nothing is missed

Every chain from a cell goes next to a larger cell in its row or column. That cell is finished, so its length is already counted in one of the two bests. And each best comes from a real cell we can jump to. So the length is neither too short nor too long.

The longest chain can start anywhere, so we keep the largest length seen. In the fourth example the last cell worked out has length 3, but the answer is 4.

### Cost

Sorting the `mn` cells takes O(mn log(mn)) time. After that, each cell does constant work: read two numbers, then update two. The sorted list of cells takes O(mn) space, which is more than the `m + n` bests.
