## Walk every cell

One update can touch the whole row, and it adds a different amount to each cell. A sum can cover the whole row too.

The simplest answer follows the statement. An update visits each cell in its range and adds the next amount. A sum adds up the cells in its range. The picture below runs the first example. Watch how many cells each call colours.

<figure data-figure="every-cell"></figure>

It is correct, because the row is always up to date. But each call can touch all N cells, so it takes O(N) time. With 100,000 calls over 100,000 cells, that is up to 10 billion steps. The row takes O(N) space.

## Store each change at the two ends

Position `p` gets `val + (p - l)`. Group it differently: `p` plus `val - l`. So an update gives every cell two things: its own position, and one constant shared by the whole range.

That makes an update cheap to store. One change at `l` starts it, and the opposite change at `r + 1` cancels it. The picture below shows both.

<figure data-figure="two-ends"></figure>

This is called a difference array: it stores only where the added amount changes. An update is now two changes, however wide its range is.

### Turning changes into a sum

A range sum is the total up to `r` minus the total up to `l - 1`. So we need the total up to any position `x`, including what the stored changes add.

Take one change at position `j`. Counting its cells from `j` to `x` seems to need both numbers at once. The trick is to count from position 0, then take away the positions before `j`.

<figure data-figure="count-from-zero"></figure>

What we multiply by depends only on `x`: `x + 1` cells, whose positions add up to `x(x + 1)/2`. What we take away depends only on the change. So we can add up all the changes first and multiply once.

Each part therefore needs two sums over the changes up to `x`: the changes, and what to take away. The picture below uses these four sums to work out the totals for both range sums.

<figure data-figure="one-total"></figure>

### Adding the changes quickly

Updates keep adding changes, so plain running totals would need fixing all along the row. A Fenwick tree, also called a binary indexed tree, avoids that. It keeps sums over blocks of positions. Each position is in only a few blocks, and a few blocks make up any total. Keep one tree for each of the four sums.

<figure data-figure="kept-sums"></figure>

### Why it's correct

Past `r`, an update's two changes cancel in every cell. Before `l`, neither is counted. In between, only the first counts, and it gives each cell its position plus `val - l`. Updates simply add up, so overlapping ranges need no special care.

When `r` is the last cell, the cancelling change lands just past the row. No sum ever reads it.

The usual mistake is to add the same `val` to every cell. The picture below runs it on six zeros.

<figure data-figure="same-amount"></figure>

Skipping an update because `val` is 0 loses the same amounts. On `[4, 9]`, `update(1, 2, 0)` still adds 1 to the second cell, so the sum is 14, not 13.

### Cost

An update stores two changes in four trees, and each takes at most about log₂ N steps, 17 here. A sum reads four trees twice. Both take O(log N) time. The trees and the starting totals take O(N) space.
