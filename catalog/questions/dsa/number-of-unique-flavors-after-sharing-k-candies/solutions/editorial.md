## Rebuild the kept candies each time

Giving away a candy doesn't always lose its flavor. Another candy of the same flavor may still be in the row. So we can't judge a block of `k` candies by what is in it. We have to look at what is left.

The simplest way tries every place the block can start. For each one, read the candies on both sides of the block and put their flavors in a set. A set keeps one copy of each flavor, so its size is the number of flavors kept.

The picture below does this for the fourth example. The grid has one row for each block. Watch how much of it turns orange.

<figure data-figure="rebuild"></figure>

The best block is the one that starts at 4. It gives away an 8, a 2 and a 9, and we still keep one of each.

This is correct, because no block is skipped. But there are `n - k + 1` blocks, and each reads `n - k` candies. That is O(n²) time when `k` is small, and O(n) space for the set. With 100,000 candies, it can read about 10 billion.

## Slide the block and count flavors

It is tempting to count all the flavors once, then subtract the number of flavors in the block. That fails when a flavor is both in the block and outside it. The picture below shows it on the row `[1, 1, 2]` with `k = 1`.

<figure data-figure="shortcut"></figure>

So knowing which flavors are in the block is not enough. We need to know how many candies of each flavor we keep. A flavor is lost only when that number reaches 0.

Keep those numbers in a hash map, from each flavor to its count. Now move the block one place. Only two candies change sides:

- The candy just behind the block comes back. If its count was 0, we gain a flavor.
- The next candy in front is given away. If its count drops to 0, we lose a flavor.

Every other candy stays where it was, so there is no need to read it again. The picture below uses the fourth example again. Watch the counts, and which of them reach 0 or leave it.

<figure data-figure="slide"></figure>

The first row of the grid is read in full, to set up the counts. After that, each row needs only two candies. A block of fixed size that moves along like this is called a sliding window.

### Why nothing is missed

The counts are right for the first block. Each move makes the only two changes there are, so they are right for every block after it. The number of flavors changes only when a count leaves 0 or reaches 0, and we check both. Every block gets its turn, so the best one is seen.

When `k` is 0, the same candy comes back and goes in one move, so nothing changes. When `k` is `n`, there is only the first block, and the answer is 0.

### Where it goes wrong

- **A set in place of the counts.** A set can't say that a second candy is still kept. In `[6, 6, 6, 6]` with `k = 1`, giving away one 6 removes the flavor, and the code returns 0. The answer is 1.
- **The size of the map as the answer.** A flavor with a count of 0 is still in the map. In `[6]` with `k = 1`, the map has one entry, but no candy is kept.

### Cost

Counting takes one pass, and each move does two updates of constant time on average. That is O(n) time, whatever `k` is. The map holds one entry for each flavor, so the space is O(n) at most.
