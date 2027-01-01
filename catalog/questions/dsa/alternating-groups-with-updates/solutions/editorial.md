## Recount every query with a sliding window

Counting the groups once is easy. But the colours keep changing between counts, so an old answer may be wrong.

The simplest way keeps only the colours, and counts again for every query. Look at pairs of neighbours. A group of `size` tiles holds `size - 1` pairs, and it alternates when all of them differ. Moving the group on by one tile drops one pair and adds one.

The picture below runs the first example. Watch which starts fail.

<figure data-figure="slide-round"></figure>

One walk round the ring answers one query. With 50,000 tiles and 50,000 queries, that is up to 2.5 billion steps. It is O(n × q) time and O(n) space.

## Cut the ring into stretches and count them by length

In that picture, only the last two tiles before the cross failed as starts. So cut the ring wherever two neighbours match. Between two cuts lies a **stretch**, where every pair differs.

**Every tile of a long enough stretch starts a group, except its last `size - 1`.** Where the stretch sits doesn't matter, only its length. So add up the tiles in all stretches of at least `size`, and take away `size - 1` for each stretch.

The picture below keeps how many stretches there are of each length, and runs the fourth example.

<figure data-figure="sum-by-length"></figure>

### When a colour changes

A tile is in only two pairs, so a change flips at most two cuts. A new cut splits one stretch in two. A cut that goes joins two stretches. To flip one, walk to the nearest cut on each side and change three counts.

<figure data-figure="flip-a-cut"></figure>

Two cases need care:

- **One cut** leaves a single stretch of `n` tiles. It starts just after the cut and ends just before it.
- **No cuts** means there is no end to lose starts at, so all `n` starts count.

A count may add up `n` lengths, and a walk may go round the whole ring. So a query can still take O(n), and the whole run O(n × q). The space is O(n).

## Keep stretch lengths and cut positions in binary indexed trees

Two things are still slow: adding up the lengths, and walking to the nearest cut. Both need sums over a row of numbers that keeps changing.

A **binary indexed tree**, also called a Fenwick tree, stores totals of blocks. Block `k` ends at place `k`, and covers as many places as the smallest power of two in `k`. For block 6 = 4 + 2, that is 2 places. To add up the first `k` places, take block `k`, step back by its size, and repeat. To change a place, update only the blocks that cover it. Both touch at most 17 blocks here.

### Add up the lengths

Keep two totals per block: stretches, and the tiles in them. Read the ones that are too short, up to `size - 1`, and subtract them from all `m` stretches and all `n` tiles.

<figure data-figure="length-blocks"></figure>

### Find the nearest cuts

A second tree counts the cuts by position. If `k` cuts lie before tile `p`, the one behind it is number `k`, and the one ahead is the next number. At the ends, wrap round to the last cut or the first.

To find a cut by its number, halve the reach each time. If a block holds too few cuts, skip it and subtract them. The picture below finds the third cut.

<figure data-figure="find-cut"></figure>

### Why it's correct

Only the two pairs beside a tile can change, and each flip replaces exactly the stretches that touch that cut. So the stored lengths always match the ring. The trap is to read the tiles as a line. On `wrap-trap` that gives 1, not 2, because the group from tile 5 goes round past the end.

### Cost

Each count or flip reads and updates a few trees, each in O(log n). Setting up adds the first cuts one by one, so the total is O((n + q) log n) time. The trees take O(n) space.
