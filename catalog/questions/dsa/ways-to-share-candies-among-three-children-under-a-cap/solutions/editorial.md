## One pass over the first child's share

Three shares have to add up to `n`, and each one has its own limit. Changing one share changes what the others can be.

The simplest way is to try every pair of shares for the first two children. The third child gets whatever is left over, so check that it is between 0 and the limit. With a limit of 50, that is 51 × 51 = 2,601 pairs. It is correct, and fast enough here. But for each first share it tries every second share, and we can skip that.

Fix the first child's share and look at the second child's. In the picture below, 6 candies are shared with a limit of 3, and the first child takes 1.

<figure data-figure="one-row"></figure>

Each extra candy for the second child is one fewer for the third. So the shares that work sit side by side, with no gaps. We only need the two ends:

- **The least.** The second child must take enough to bring the third down to the limit: `rest - limit`, or 0 if that is negative. Here `rest` is what the first child left over.
- **The most.** The second child can't pass the limit, or take more than `rest`.

Then **most − least + 1 counts the whole row at once**. The picture below does this for every first share. Watch the crossed boxes: none of them is ever tried.

<figure data-figure="count-rows"></figure>

The rows give 1 + 2 + 3 + 4 = 10 ways.

### When no share works

Sometimes the least is above the most. The picture below has 4 candies and a limit of 1.

<figure data-figure="no-room"></figure>

The code adds a row only when the most is at least the least. Without that test, the first row would add 1 − 3 + 1 = −1, and the answer would be −1, not 0.

### Why it's correct

Every way has one first share, and that share is tried once. In its row, a second share below the least puts the third child over the limit. One above the most breaks the second child's limit, or hands out candies we don't have. Every share between the two works. So each way is counted once, and nothing else is.

Both ends need care when few candies are left. Take the hidden test `one-candy-tight`, with 1 candy and a limit of 1. When the first child takes it, `rest` is 0. The least would be −1 and the most would be 1, but the second child can only take 0. Leave out either guard, and the code returns 4 instead of 3.

The third child's limit is easy to forget. The picture below limits only the first two children, and counts 4 ways where there are none.

<figure data-figure="third-unchecked"></figure>

### Cost

The first child takes from 0 up to the smaller of `n` and the limit, so there are at most 51 rows here, each a few sums. That is O(n) time, where trying every pair is O(n²). Only a few numbers are stored, so it takes O(1) space.
