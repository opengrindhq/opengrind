## Try every order

Any two numbers can be made neighbours, but each number has only two places beside it. A pair that makes one large gap may leave small gaps for the rest.

The plain way is to try every order. Turning the circle doesn't change its total, so one number can stay at the top while the others move. For each order, add up the gaps and keep the largest total.

The picture below does this for the fourth example, `[4, 7, 1, 2]`. Watch the list of orders grow: the totals are 12 or 16.

<figure data-figure="every-order"></figure>

It is correct, because no order is skipped. But `n` numbers have `(n - 1)!` orders with one held in place, and each takes `n` steps to add up. That is O(n!) time and O(n) space. Ten numbers already mean 362,880 orders, and the input can hold 5,000.

## Zigzag through the sorted values

Look at what one gap does to the total. The gap between 5 and 1 is 5 − 1: it adds the larger number and takes away the smaller one.

Every number is in two gaps, one on each side. So each number is used twice, and each use is either added or taken away. We want the large numbers added both times and the small ones taken away both times.

That happens when every large number sits between two small ones. So sort the values and fill the circle from the two ends in turn: the smallest left, then the largest left, and so on. This is a greedy choice, because each spot takes the best value left and never changes it.

The picture below fills the circle for the first example, `[3, 1, 4, 1, 5]`. Watch `lo` and `hi` close in on the middle value, and the line swing between low and high.

<figure data-figure="fill-circle"></figure>

Now add the gaps around the finished circle. In the grid, each value has two cells. Watch which ones turn green for added, and which turn orange for taken away.

<figure data-figure="add-gaps"></figure>

### Why no order does better

With `n` numbers there are `n` gaps. Every order adds `n` of the cells and takes away the other `n`. The total can't be more than the `n` largest cells minus the `n` smallest.

The zigzag reaches exactly that. Each number from the larger half is added twice, and each from the smaller half is taken away twice. With an odd count, the middle number is added once and taken away once, so it cancels out. Equal neighbours make a gap of 0, so it doesn't matter which of them counts as the larger.

Leaving the values in sorted order looks tidy, but it fails. The total is then only twice the distance from smallest to largest. On `[1, 1, 10, 10]` that gives 18, and the answer is 36.

The last gap is easy to miss too. Without the one from the last spot back to the first, `[10, 2]` gives 8 in place of 16.

### Cost

Sorting takes O(n log n) time. Filling the circle and adding the gaps are one pass each, so sorting sets the cost. The sorted copy and the circle hold `n` values each, which is O(n) space.
