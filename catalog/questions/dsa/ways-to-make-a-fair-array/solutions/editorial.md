## Rebuild the list for each removal

Removing one value does more than take a number away. Every value after it moves one place left, so an even position becomes odd and an odd one becomes even. Both sums can change completely.

The direct way is to try each removal. Build the list without that value. Add up its even positions and its odd positions, and count the removal if the two sums match.

The picture below does this for `nums = [2, 6, 3, 4, 8, 5]`. Blue values add to the even sum and orange values to the odd sum. Removing position 1 or position 4 leaves a fair list, so the answer is 2.

<figure data-figure="rebuild"></figure>

This is correct, because it checks every removal exactly as the question asks. But each of the `n` removals adds up `n - 1` values. For 100,000 values that is about 10 billion additions, so it takes O(n²) time. The shorter list takes O(n) space.

## Track even and odd totals on each side of the position

To avoid rebuilding, look at what one removal really changes. The picture below keeps each value in its own column and colours a row for every removal. Compare each row with the top one.

<figure data-figure="switch-sides"></figure>

Values before the removed one don't move, so they keep their colour. Values after it all move by one place, so each of them switches colour. That holds for every removal.

So we don't need the values themselves, only four totals: the even and odd positions before `i`, and the even and odd positions after `i`. "Even" and "odd" here mean the original positions. The new sums then cross over:

- new even sum = even before + odd after
- new odd sum = odd before + even after

One pass finds the even and odd totals of the whole list. A second pass walks `i` from the left and keeps the two totals before `i`. The totals after `i` come from subtracting: the whole total, minus what is before, minus the value at `i` if it stands on that side.

The picture below runs this on the same list. Watch the small table: the blue cells make the even sum and the orange cells make the odd sum.

<figure data-figure="one-pass"></figure>

A total of everything before a position is called a prefix sum, and everything after it is a suffix sum. Here we keep one of each for even positions and one for odd positions.

### Why it is right

Every value except the removed one is in exactly one of the four totals. The ones before `i` keep their side and the ones after `i` switch, so the crossed sums are the true sums of the shorter list. Every position is tested once, so the count is exact.

### The slip to avoid

It is easy to add the two even totals together and the two odd totals together. That treats the later values as if they never moved. The picture below makes this slip on `[2, 3, 2, 3, 2, 3]`, the test `shift-trap`. It returns 3, but the answer is 1.

<figure data-figure="no-switch"></figure>

A list with one value is worth checking too. Removing it leaves an empty list, both sums are 0, and the answer is 1. The test `single-value` checks this. The code needs no special case for it.

### Cost

One pass finds the totals and one tests the positions, each with constant work per value. That is O(n) time. Only a few totals and the count are kept, so it is O(1) extra space in most languages. The Python version slices the list to add up each side, which briefly copies half of it.
