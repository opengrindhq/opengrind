## Sort, then split into blocks

One mailbox is easy to place well for a few houses. The hard part is that every house must pick a mailbox, and one choice changes the rest.

We could try every set of `k` spots. On a street of 10,000 spots, even 3 mailboxes give over 100 billion sets, and each one means measuring every house. So we look for what a best plan must be like, in three steps.

### Houses that share a mailbox are neighbours

Sort the houses. If two houses walk to the same nearest mailbox, every house between them can use it too. Any mailbox nearer to the house between would also be nearer to one of the outer two. So the sorted list splits into `k` blocks of neighbours, one block for each mailbox.

No block needs to be empty. There are at least as many houses as mailboxes, so a spare mailbox can stand on a house that shares one. That never makes a walk longer.

### A block's mailbox stands on its middle house

Where does one block put its mailbox? The picture below pairs the houses from the outside in. Watch what each pair must walk, wherever the mailbox goes.

<figure data-figure="middle-house"></figure>

With an odd number of houses, the middle one has no pair. The mailbox stands on it, so it walks 0. This middle house is called the median.

The average position looks just as fair, but one far house pulls it away. The test `far-outlier` has houses 1, 2 and 100, and one mailbox.

<figure data-figure="far-house"></figure>

So each block has one fixed total walk. We work them all out once and keep them in a grid. The picture uses `houses = [5, 20, 2, 11]`, sorted.

<figure data-figure="block-walks"></figure>

### Only the last block has to be chosen

Now the only choice is where to cut. For 100 houses and 50 mailboxes there are about 5 × 10^28 ways to cut, still far too many.

Look at the last block only. Once we fix where it starts, the houses before it are a shorter street with one mailbox fewer. How they are cut doesn't change the last block's walk. So we need only their least total, and we can save it.

`best[j][i]` is the least total for the first `i` houses with `j` mailboxes. To fill it, try every start for the last block. Add the block's walk to the least total for the houses before it, and keep the lowest sum.

The picture runs the same houses with `k = 2`. Watch the last three steps, where the last block shrinks from three houses to one.

<figure data-figure="best-cut"></figure>

On this street each later start is better. On others it is not, and a higher sum is ignored. Saving answers for shorter streets and building longer ones from them is called dynamic programming.

### Why nothing is missed

Take any way to cut the first `i` houses into `j` blocks. Its last block starts somewhere, and we tried that start. The houses before it can't total less than the number we saved. So no cut beats the one we keep.

Cutting at the widest gaps feels natural, but it can fail. In `row-of-tens` all gaps are equal, so they say nothing about where to cut. Cutting off one end house gives 6, and the answer is 4.

### Cost

There are about n² / 2 blocks, and adding up a block's walks takes up to `n` steps. The second grid has up to `k · n` boxes, and each tries up to `n` starts. Since `k` is at most `n`, the time is O(n³), about a million steps for 100 houses. The two grids take O(n²) space.
