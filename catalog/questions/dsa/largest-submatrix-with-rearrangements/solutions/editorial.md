## Count stacked ones and sort each row

The columns that would make the best block may sit far apart. We can move them together, but there are many orders to choose from. Ten columns already have more than 3 million.

The simplest way is to try every order, and look for the largest rectangle in each. That is correct, but far too slow. Two observations remove almost all of that work.

### Count the ones standing on each row

Every rectangle has a bottom row. So take the rows one at a time, and call the current one the floor.

For each column, count the 1s that stand straight up from the floor, stopping at the first 0. That count is the column's height. Moving down a row is cheap: a 1 adds one to the height, and a 0 sets it back to 0.

The picture below does this on the fourth example. Watch column 1: the 0 in the middle row resets it.

<figure data-figure="floors"></figure>

Moving a column doesn't change its height. So on one floor, the grid is now just a list of heights.

### Take the tallest columns first

A block needs columns that are side by side, and any set of columns can be put side by side. So the order is no longer a problem. We only choose which columns to use.

Say the block is 3 columns wide. It is as tall as the shortest column in it. **So for each width, the best choice is simply the tallest columns.** Sort the heights from tallest to shortest. The first `width` heights are the best ones, and the last of those is the height of the block:

`area = tallest[width - 1] × width`

The picture below tries every width on every floor. Each step takes in one more column, and the block gets wider but often lower. The grid at the bottom keeps each area. On floor 2, watch the middle widths: the best block is neither the tallest nor the widest.

<figure data-figure="tallest-first"></figure>

Choosing the option that looks best at each point, as we do here, is called a greedy choice.

### Why nothing is missed

Take the best rectangle in any order of the columns. It stands on some floor and uses some number of columns. Swap those columns for the same number of tallest ones. The shortest of them is at least as tall, so the area is no smaller. We measured that block.

Each floor may sort the columns differently. That is fine, because the answer is one rectangle, and it needs only one order.

A tempting shortcut is to multiply the tallest height by the number of columns that have any height. The picture below runs it on a small grid. It treats a short column as a tall one, and returns 6 where the answer is 3.

<figure data-figure="short-column"></figure>

Sort a copy of the heights, not the list itself. The next row adds to each column's own height, so the original order must survive. Sorting in place returns 4 on the second example, where the answer is 6.

### Cost

With `m` rows and `n` columns, each row takes O(n) work to update the heights and O(n log n) to sort them. That is O(m × n log n) time in all. The heights and their sorted copy hold one entry for each column, so it is O(n) space.
