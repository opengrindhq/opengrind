## Try every order

The values are fixed, but their order decides every running total. Move one value to the front and all the totals after it may change. So it isn't clear where to start.

The simplest way is to try everything. For each order, work out the running totals, count the positive ones, and keep the best count.

The picture below does this for the fourth example. Each row is one order. At the last step, compare the blue row with the others, one column of totals at a time.

<figure data-figure="every-order"></figure>

It is correct, because the best order is one of those tried. But `n` values have n! orders, and 12 values already give about 479 million. Each order takes `n` additions, so the time is O(n! × n). The space is O(n), for one order and its totals.

## Add the largest values first

The blue row shows something useful. Its order isn't best only at some places. In every column, no other order has a larger total.

To see why, forget the other places and look at one. The running total after three values depends only on which three come first. Their order among themselves doesn't matter. The picture below asks which three to pick, on the second example.

<figure data-figure="one-place"></figure>

So the total after three values is largest when the three largest values come first. The same holds after one value, after two, or after any other number.

Can one order do that at every place? Yes. The three largest values are the two largest and one more. So sort the values with the largest at the front, and every running total is as large as it can be, all at once.

The picture below builds that order. Watch each row: it keeps the row above and adds one value. A green total counts.

<figure data-figure="every-place"></figure>

The picture ends with a score of 3. The code does the same with one running total and one counter.

### Why it's correct

Take any place. If the total there is positive, we count it. If it isn't, even the largest values can't make it positive there, so no order can score at that place. We count every place that any order could count, so no score is higher.

This is a greedy choice: take the largest value left, every time. It is safe here because it never makes a later place worse.

### Mistakes to avoid

Adding the smallest values first pushes the totals below zero at once. On `smallest-first-trap`, with 5 and −4, it scores 1. The answer is 2.

Counting only the positive values is not enough. On the first example, 4 + 2 + 1 is enough to absorb the −6, so all four totals are positive.

Counting a total of zero gives 4 on `pair-of-dips`. There, 10 + 8 − 9 − 9 is exactly zero, and the answer is 3.

The total can pass the 32-bit limit. On `large-all-max` it reaches 100 billion, so C++ and Java need a 64-bit total.

### Cost

Sorting `n` values takes O(n log n) time. Adding them up takes O(n), which is less. The sorted copy takes O(n) space.
