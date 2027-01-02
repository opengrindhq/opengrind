## Try every block on every step

One cell can have thousands of blocks around it, and every block may send the 1 somewhere else. So first, where does one block send it?

A reversal swaps mirror cells. If the 1 is on cell `q`, and the block runs from `s` to `end`, the 1 lands on `s + end - q`. It ends up as far from one end as it was from the other.

To find the fewest moves, work outward from `p`. First come the cells one move away, then the cells two moves away, and so on. A queue, a first-in, first-out list, keeps that order. The first time we reach a cell is the cheapest, so each cell is worked on once. This is breadth-first search.

From each cell, the simplest plan tries every block that holds the 1. The picture below runs it on the first example. Watch the landings as the block slides one cell right.

<figure data-figure="every-block"></figure>

Five blocks were tried, and only one found a new cell. The rest landed on a banned cell, stayed put, or went back.

That waste grows. A cell can have up to `k` blocks, so this is O(n × k) time and O(n) space. With 100,000 cells and blocks of 50,000, that is about 2.5 billion tries.

## Search that jumps over reached cells

Slide the block one cell right. Both of its ends move by one, so the landing `s + end - q` moves by two. So a cell's landings are two apart: all even or all odd.

Now split the cells into two rows, even cells and odd cells. Every landing of one cell then sits side by side in one row. We only need the first and last landing, which come from the first and last block that hold the 1.

The picture below runs the search on the fourth example. The landings are orange. Watch how few of them are new.

<figure data-figure="one-run"></figure>

Finding the landings is now quick. But reading every landing would still look at finished cells again and again. We want to go straight to the next free cell.

So give every position in the two rows a link. A free position links to itself. When a cell is reached, or is banned, link it to the position after it. Following links from any position then leads to the next free one.

The picture below is the same run, one link at a time. Watch cell 5's turn: the links go past cells 2 and 4 in one lookup.

<figure data-figure="jump-links"></figure>

After each lookup, the links it used are pointed straight at the place it found, so the next lookup is shorter. That is called path compression. Links that lead to a shared end like this are a disjoint set union, also called union-find.

### Why it's correct

Every free landing is found, because links only pass over cells that are reached or banned. A reached cell already has its fewest moves, since the search works outward. A banned cell may never be landed on. So nothing that matters is skipped.

Only the landing cell matters, not the rest of the block. Take 6 cells, the 1 on cell 0, cell 3 banned and blocks of 6. The one block holds the banned cell, but the 1 lands on cell 5, so cell 5 takes 1 move. Refusing that block would return -1 there.

Blocks must also stay inside the row. Near an end, fewer blocks fit, so the first and last start are cut to `max(0, q - k + 1)` and `min(q, n - k)`.

### Cost

Each cell is reached at most once, and each worked cell adds one lookup that finds nothing. So there are fewer than `2n` lookups. With path compression, each costs O(log n) on average. That is O(n log n) time in all, and close to linear in practice. The links, the answers and the queue take O(n) space.
