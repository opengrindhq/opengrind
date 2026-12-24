## Add up every last block

A board 30 columns wide has more than 9 billion covers, so we can't list them. We need to count covers without building them. The trouble is the tromino, which leaves one row a square ahead of the other.

So don't take covers apart tile by tile. Cut one straight down at the last place where the cut crosses no tile. What comes after that cut is the last block. What comes before it is a cover of a narrower board.

How many ways can a last block be built? The picture below goes through the widths.

<figure data-figure="last-blocks"></figure>

A block 1 or 2 columns wide has one way. Every wider block has two. It starts with a tromino, flat dominoes stretch it, and another tromino ends it. The only choice is which row goes ahead first.

Now the count follows. For each place the last block can start, take the count for the columns before it. Multiply by the ways to build the block, one or two, and add them all up.

Step through the picture, which does this for every width up to 6. Blue shares go in once, and orange shares go in doubled.

<figure data-figure="every-block"></figure>

An empty board counts as one cover, with no tiles. Without that 1, every count would be zero.

Nothing is missed and nothing is counted twice, because every cover has exactly one last block. The common mistake is to stop at blocks 3 columns wide. On `n = 4` that gives 9, but the answer is 11.

Each width adds up all the widths before it. That is O(n²) time, and O(n) space for the counts. At `n = 1000` it is about half a million additions.

## Build the count from the last three widths

Those sums do the same work again and again. Look at the grid once more, and compare each row with the row above it.

<figure data-figure="same-row"></figure>

Take any cover and make its last block one column wider. That gives a cover of the next width, so the row above repeats. Only two things change:

- A block that was 2 wide becomes 3 wide, which has two ways, not one. That adds the count three columns back once more.
- A new last block, an upright domino, can follow any cover one column narrower. That adds the count one column back again.

So with `f(n)` for the count at width `n`, `f(n) = 2 × f(n - 1) + f(n - 3)`. The picture below fills the same boxes this way. Watch the two arrows: they are the only boxes each step reads. Widths 1 and 2 are small enough to fill in directly.

<figure data-figure="three-counts"></figure>

Building each count from smaller counts already known is called dynamic programming. A rule like this one, from a few earlier counts, is a recurrence.

### Why it's correct

The new row is the old row plus the two changes, and the old row's total was already right. The rule needs a count three columns back, so widths 0, 1 and 2 are given: 1, 1 and 2.

Leaving out the trominoes gives 3 on `n = 3`, where the answer is 5.

### Keep the numbers small

From width 3 on, the counts more than double with each column. Take the remainder at every step, not at the end. Otherwise they pass the largest signed 64-bit integer before width 60.

Even with the remainder, one sum can reach about 3 billion. That is too big for a signed 32-bit integer, so C++ and Java add in 64 bits.

### Cost

The loop does one short step for each width, so it takes O(n) time. It keeps three counts however wide the board is, so it uses O(1) space.
