## Try every split

The two groups can have any sizes, and we don't know which numbers belong together. Matching averages is also harder to aim for than matching sums.

The simplest way is to try every group A and give B the rest. Checking a split takes one fact. If both groups have the same average, mixing them back together doesn't change it. So that average is also the average of the whole list.

So a split works exactly when `sum of A ÷ size of A` equals `total ÷ n`. Multiply both sides out, and there is no division to round: `sum of A × n` must equal `total × size of A`.

The picture below does this for every split of the second example. Watch the last column.

<figure data-figure="splits"></figure>

It is correct, because no split is skipped. But `n` numbers have about 2ⁿ splits, and each takes up to `n` steps to add up. That is O(2ⁿ · n) time and O(1) space. With 30 numbers it is about a billion splits, which is too slow.

## Subset sums by size

The last column never depended on which numbers were in A, only on how many. So a group of `k` numbers must have one exact sum: `k × total ÷ n`.

The two groups together hold `n` numbers, so one of them holds at most half. We only look for that smaller one. The picture below works out the sum each size needs on the first example.

<figure data-figure="needs"></figure>

A size whose sum is not a whole number is ruled out at once. For the others, one question is left: can some `k` of the numbers make that sum?

Many different groups have the same size and the same sum, and we don't care which one we find. So keep a grid of boxes. A mark in row `k`, box `s` says that some `k` of the numbers seen so far sum to `s`.

Take the numbers one at a time. A new number `x` can join any group of `k - 1` numbers. That moves its mark one row down and `x` boxes right. The picture below fills the boxes for `[1, 2, 4, 5]`.

<figure data-figure="fill"></figure>

Then read one box for each size. Watch the box at 3: one row has it and the other doesn't.

<figure data-figure="look-up"></figure>

Deciding for each number whether it is in or out, and keeping only the sums reached, is called 0/1 knapsack. Here there is one row of sums for each group size.

### Why it's correct

Every number is tried both in and out of every group. So a box is marked exactly when some group of that size has that sum. A marked box at the needed sum gives a group with the overall average, and the numbers left then have it too.

Two details matter:

- **Fill the large sizes first.** Row `k` reads row `k - 1`. If that row had already taken `x`, the same number would be counted twice.
- **Never round the needed sum.** For `[9, 7, 7]`, a single number would need 23 ÷ 3, about 7.67. Rounding down gives 7, which is in the list, but the answer is `false`.

### Cost

Let `S` be the total. The grid has about `n / 2` rows and `S + 1` boxes in each. Each of the `n` numbers updates every row, so the time is O(n² · S) and the space is O(n · S).

The Python code stores each row as one big integer, with bit `s` as the mark for sum `s`. Moving a whole row right by `x` is then a single shift.
