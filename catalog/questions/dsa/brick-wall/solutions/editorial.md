## Try a line at every position

A line can stand anywhere inside the wall, and every row breaks in different places. A spot that is good for one row may cut a brick in the next.

The simplest way is to try them all. Widths are integers, so every join is at a whole position. A line between two whole positions cuts a brick in every row, so only whole positions are worth trying. For each one, walk every row to the brick that reaches the line. If that brick ends past the line, the line cuts it.

The picture below runs this on the first example, `wall = [[2, 1, 3], [3, 3], [1, 4, 1], [3, 2, 1]]`. Each step stands the line at one position and fills one column of the grid. A cross is a brick cut. Watch the cells without a cross.

<figure data-figure="every-line"></figure>

No position is skipped, so it is correct. For a wall `W` wide with `B` bricks it takes O(W × B) time. The list of cut rows takes O(R) space for `R` rows. But one brick can be 2,147,483,647 wide, so there may be billions of positions. Most of them have no join at all, like position 4 here.

## Count the joins at each position

Look at the cells without a cross. Each is a row with a join exactly where the line stands. Every other row loses one brick. So at any position:

bricks crossed = number of rows − rows with a join there

The number of rows never changes. So the best line stands where the most rows have a join, and we only have to count joins.

Finding a row's joins takes one walk along it. Keep a running total of the brick widths, which is where each brick ends. Every total before the last one is a join. Such a running total is called a prefix sum.

For the counting, use a hash map, a table that finds the value stored for a key in about constant time. The key is a position, and the value is how many rows have a join there.

The picture below runs this on the same wall. Each step lands on one join and tints its cell of the grid. Watch how few cells it touches, and which count grows.

<figure data-figure="count-joins"></figure>

Seven joins gave the answer, where the first approach checked all twenty cells.

### Why nothing is missed

Every join of every row is counted once, so each count is exact. A position missing from the table has no joins, so a line there crosses every row. No line does worse than that.

If no row has a join, the largest count stays 0. The answer is then the number of rows. That is right, because every row is one brick from side to side.

Three mistakes to avoid:

- **Counting the last brick's end.** That is the wall's right side, and all rows share it. On `[[3], [3], [3]]` the mistake returns 0, but the answer is 3.
- **Trying only the joins of the top row.** On `[[4, 1], [2, 3], [2, 3]]` the top row's join gives 2. The best line is at position 2, lower down the wall, and crosses 1 brick.
- **Adding in 32 bits.** A row can be wider than a 32-bit integer holds, so use a 64-bit total in C++ and Java.

### Cost

Each brick is read at most once, so this is O(B) time. The map holds at most one entry for each join, so it takes O(B) space. The width of the wall no longer matters.
