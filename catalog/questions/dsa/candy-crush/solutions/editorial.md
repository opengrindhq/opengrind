## Repeat the crush and settle round until nothing lines up

The rules are easy to state. The hard part is order: clear a candy or let one fall too early, and a line that should have counted is gone.

### What goes wrong if you clear as you go

The first idea is to clear each line the moment you find it. The picture below tries that on a board where a row of three 1s crosses a column of three.

<figure data-figure="one-by-one"></figure>

Clearing the row took the top candy off the column. The two 1s left are too few to be a line, but they should have gone too.

So a round has two separate parts. First mark every line on a board that doesn't change. Only then clear anything.

### Mark every line

Visit each cell. If it is not empty, compare it with the next two cells to its right, then with the next two below. When all three match, mark all three.

That is enough to find every line. A line of three is found from its first cell, and a longer line is covered by threes that overlap. Marks go in a separate set, so a candy marked by one line is still on the board for the next.

The picture below runs the scan on a board with one more trick in it. Watch the 1 where the row and the column cross.

<figure data-figure="mark-lines"></figure>

### Clear, then let each column fall

Now empty all the marked cells at once. Columns don't affect each other as they fall, so settle them one at a time. Collect the candies the column still holds, from top to bottom. Put them back at the bottom in the same order, with the empty cells above them.

<figure data-figure="settle"></figure>

### Go round again

A fall can bring matching candies together. The 3 in the top row drops three places and lands between two other 3s. So one round is not enough. Repeat all three parts until a scan marks nothing.

The picture below shows the whole run, one scan at a time. The row under the board counts how many candies each round marked.

<figure data-figure="rounds"></figure>

Following a set of rules step by step like this is called simulation.

### Why it's correct

Every line in a round is judged on the same board, which is what the rules ask. When a scan marks nothing, nothing clears and nothing falls. The next scan would see the same board, so it is safe to stop.

Empty cells need one check. Three `0`s in a row are not a line, so the scan skips them. Without that check, the first example never ends: its empty top row is marked in every round.

### Cost

Each round that clears something removes at least three candies. A board of `m × n` cells can have at most `mn / 3` such rounds, plus the last scan that finds nothing. Each round visits every cell a fixed number of times. That is O(m²n²) time in the worst case. At 50 by 50, that is at most about 834 scans of 2,500 cells, or 2 million cell checks.

The working copy and the marks each take one entry per cell, so the space is O(mn).
