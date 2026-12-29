## Fill the most repeated places first

Blocks overlap, so one cell counts in many blocks at once. Putting a one down affects all of them, and it is hard to see which cells are worth it.

You could try every filling. But even a grid of 28 cells has about 268 million of them. We need a rule that keeps every block within the limit without looking at each one.

### Every block holds the same letters

Take a tile the size of a block and give each of its places a letter. Stamp the tile over the whole grid. The picture below does this for the fourth example, then moves a block around. Watch which letters it loses and which it gains.

<figure data-figure="every-block"></figure>

Every block holds each letter exactly once, wherever it is. So choose `limit` letters and put a one on all their copies. Then every block holds exactly `limit` ones.

### Which letters to choose

Each chosen letter costs the same: one place in each block. But some letters have more copies in the grid, because the last tiles are cut off. A letter with more copies gives more ones for the same cost.

A row of the tile comes up `height // n` times. The first `height % n` rows come up once more. Columns work the same way, with `width`. A letter's copies are its rows times its columns, so there are only four groups of letters.

<figure data-figure="count-copies"></figure>

Now go through the groups, most copies first, and take letters until the limit is used up. Taking the best choice at each step like this is called a greedy method. Watch the green cells: they are the ones.

<figure data-figure="spend-the-limit"></figure>

### Why nothing beats it

Must a letter be all ones or all zeros? No, but mixing doesn't help. The picture below lays twelve blocks over the grid, placed so that they cover every letter equally.

<figure data-figure="even-blocks"></figure>

A one uses up room in every block over it. So the number in a cell is the price of a one there. Each block has room for 4, so any filling has 12 × 4 = 48 to spend.

Buy the cheapest cells first. Six copies of A at 2 each cost 12. Eight copies of D and G at 3 each cost 24. The last 12 buy three cells at 4 each. That is 6 + 8 + 3 = 17 ones, and no way of spending 48 buys more.

Such a set of blocks exists for every grid, and more copies always means a lower price. Say the height is `R` whole tiles and `x` rows more. For each `k` from 0 to `R - 1`, start `R - k` blocks at row `k * n` and `k + 1` blocks at row `k * n + x`. Do the same for columns, and pair every row start with every column start.

### The trap

The counting matters. A near miss takes the first `limit` places in reading order. The picture below runs it on a grid 4 wide and 3 high, with blocks of 3 by 3 and a limit of 3.

<figure data-figure="reading-order"></figure>

### Cost

There are always four groups, whatever the size of the grid. Counting, sorting and walking them takes O(1) time and O(1) space.

Counting the copies of each of the `n * n` places one by one also works. It takes O(n² log n) time with the sort, and up to a million places are still fine.
