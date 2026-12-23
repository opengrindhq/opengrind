## Try every jump into each cell

The hard part is choosing where to land. The longest jump may land on a poor cell, and a shorter one may land on a good one.

The simplest way is to choose nothing and work out every cell. Let `fewest[j]` be the fewest jumps to get to cell `j`. Cell 0 takes none.

For any later cell, look at each earlier cell `i` whose longest jump gets that far. One more jump from there makes `fewest[i] + 1`. Keep the smallest. Jumps only go forward, so if we fill the cells from left to right, every count we add to is already final. Reusing smaller answers like this is called dynamic programming.

The picture below walks the first example. The grid has a cell for every jump: row is the cell you jump from, column the cell you land on. Each step tries one jump. Grey jumps are too long to make.

<figure data-figure="every-jump"></figure>

It is correct, because no jump is skipped. But 10,000 cells make about 50 million pairs to check. That is O(n²) time, and `fewest` takes O(n) space. We need a way to skip most of those jumps.

## Spend a jump at the end of each block

Look at the finished counts: 0, 1, 2, 2, 2, 3. They never go down. A jump can always be cut short, so any cell you jump over could be landed on instead, in the same number of jumps.

So the cells with the same count sit side by side, in a block. To know a block, we only need its last cell, and that is the furthest cell any cell of the block before it can jump to.

Now one walk from left to right is enough. Keep two positions. `end` is the last cell of the current block. `reach` is the furthest cell that one more jump can get to, from the cells walked so far. At cell `i`, raise `reach` to `i + nums[i]` if that is larger. When `i` arrives at `end`, spend a jump, and the next block ends at `reach`.

The picture below runs this on the same example. In the row of jumps spent, each block has its own colour. Watch cell 3: it raises `reach`, but no jump is spent until the block ends at cell 4.

<figure data-figure="blocks"></figure>

Brute force checked all fifteen pairs in the grid. Here each row needs only its longest jump.

### Why it is the fewest

When the walk arrives at `end`, every cell of the block has been asked how far it can go. No cell past `end` can be reached with the jumps spent so far, so one more is needed. And that jump gets as far as any jump could. This is a greedy method. It is also a breadth-first search, which visits cells in order of their jump count.

### Two traps

Don't land on the biggest number in range. What counts is the position plus the number. The picture below shows the biggest-number rule on `[3, 3, 1, 2, 1, 2]`, where it takes 3 jumps instead of 2.

<figure data-figure="biggest"></figure>

Stop the walk before the last cell. On `[1, 0]` the second block ends exactly on the last cell. Walking onto it would spend a second jump, but the answer is 1.

### Cost

Each cell is walked once, with constant work, so the time is O(n). Only the count and a few positions are kept, so the space is O(1).
