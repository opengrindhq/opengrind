## Try every split of the ends

An end card may be small and still worth taking, because of the card behind it. So we can't judge a card by looking at the two ends.

But the order of the takes doesn't change the score. Only one thing does: how many of the `k` cards come from the left. If `a` come from the left, the other `k - a` come from the right.

So try every `a` from 0 to `k`. Add up the cards for each split and keep the largest.

The picture below does this for `card_points = [2, 9, 1, 4, 3, 6]` with `k = 3`. Each row of the grid is one split. Watch the orange cards, the ones not taken.

<figure data-figure="every-split"></figure>

It is correct, because every way to take `k` cards is one of these splits. But there are `k + 1` splits, and each adds up `k` cards. That is O(k²) time and O(1) space. With `k` at 50,000 it is about 2.5 billion additions, which is too slow.

## Cheapest leftover block

In every row of that grid, the cards left behind sit side by side. There are always `n - k` of them.

The points on all the cards never change. So the score is that total minus the points left behind. **The best score leaves the cheapest block of `n - k` cards.**

This turns two ends into one block, and a block is easy to move. Slide it one place right: one card enters, one leaves, and the rest stay. Add the one that enters, subtract the one that leaves, and you have the new sum. This is a sliding window of fixed size.

The picture below uses the same grid. Row 1 is still the split that takes one card from the left. Watch how few cards each step reads, and which row turns green.

<figure data-figure="slide"></figure>

The cheapest block, 1 + 4 + 3 = 8, is what the best split leaves behind: 25 − 8 = 17.

### Why nothing is missed

Each split leaves one block, and each block of `n - k` cards comes from one split. A block that starts at position `a` means `a` cards were taken from the left. The window visits every start from 0 to `k`, so it covers every split.

When `k` equals `n`, the block is empty. Its sum is 0 and stays 0, so the answer is the total. The code needs no special case.

### The traps

**Taking the bigger end each time.** This is the first idea most people have. The picture below runs it on the same cards.

<figure data-figure="greedy"></figure>

It scores 13, not 17. The 2 has to be taken first to reach the 9.

**Looking for the best `k` cards in a row.** The cards you take can come from both ends, so they need not be side by side. On `[5, 1, 1, 9]` with `k = 2`, that search returns 10. The answer is 14, one card from each end. It is the cards you leave that are side by side.

### Cost

Adding up all the cards reads each one once. Each slide then takes constant work, and there are `k` of them. The time is O(n). Only a few numbers are kept, so the space is O(1).
