## Try every first group

One number in the wrong group can spoil a split, and nothing about a number says which group it belongs in.

A natural rule is to share the numbers out from largest to smallest, each to the lighter group. The picture below runs it on the test `greedy-trap`. Watch the last number.

<figure data-figure="greedy"></figure>

The rule never looks ahead, so an early choice can't be undone. To be sure of the answer, we have to compare splits.

The simplest way is to try them all. Pick `n` of the `2n` numbers for the first group, and the rest form the second. Measure the gap between the sums, and keep the smallest. The picture below does this for the fourth example.

<figure data-figure="every-group"></figure>

It is correct, because no split is skipped. But 30 numbers have about 155 million ways to pick 15 of them. Each pick adds up `n` numbers, so the time is O(n · C(2n, n)), where C(2n, n) is the number of picks. That is too slow. The space is O(n), for the current pick.

## Pair the sums of two halves

Thirty numbers have too many picks, but 15 numbers have only 2^15 = 32,768. So cut the array into a left half and a right half. Every first group is some numbers from the left plus some from the right. Its sum is one left sum plus one right sum.

### Keep the sizes right

The first group must hold exactly `n` numbers. If it takes `k` from the left half, it takes `n - k` from the right. So file each half's sums by how many numbers they use. The picture below does this for the second example, then matches the rows.

<figure data-figure="by-size"></figure>

Skipping the sizes gives wrong answers. On `ignore-size-trap`, `[1, 1, 1, 9]`, groups of any size reach a gap of 6 by leaving 9 alone. With two in each group, the best is 8.

### Find the best partner

Joining every left sum with every partner would be all the splits again. We only need the best partner for each left sum.

The two groups together make `total`, so a perfect first group sums to half of it. A left sum `a` therefore needs a right sum as near as possible to `total / 2 - a`. The gap is twice the distance from that value, so the nearest right sum gives the smallest gap.

In a sorted row, the nearest is one of two neighbours: the first sum that is large enough, or the one just before it. A binary search finds that place. Watch how few cells each row measures.

<figure data-figure="join"></figure>

Ten of the 20 splits were measured here. With 30 numbers, it is at most 65,536 of the 155 million. Splitting the input in two and joining the results like this is called **meet in the middle**.

### Why nothing is missed

Every first group has one left part and one right part, and their sizes add to `n`. So each split is one cell of the grids. A cell is crossed out only when a cell in its row is at least as good. The smallest gap is therefore always measured.

Both neighbours are checked because the needed value may fall between them. Checking only the sum just below it misses an exact match. On the first example, that returns 2, and the answer is 0.

If `total` is odd, half of it isn't an integer. The code rounds the needed value up, and the two neighbours are still the right ones to check.

### Cost

Each half has 2^n picks, and adding up each one takes up to `n` steps. Sorting costs O(2^n · n) in all. So do the binary searches, one for each of the 2^n left sums. The total time is O(2^n · n). Both lists of sums are stored, which takes O(2^n) space.
