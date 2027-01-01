## Check every permutation

One permutation is easy to check. The hard part is that there are far too many of them.

Start with the direct way anyway. Take the values in every order. For each order, count the inversions up to each position, and compare with the requirements that end there.

The picture below does this for the third example. It wants 0 inversions up to position 0, 0 up to position 1, and 2 up to position 2. Watch the order 2, 0, 1: its total is right, but it already has one inversion too early.

<figure data-figure="every-order"></figure>

It is correct, because no order is skipped. But `n` values have `n!` orders, and each takes O(n²) to check. That is O(n! · n²) time and O(n) space. Twelve values already have 479 million orders, and `n` goes up to 300.

## Count by inversions, summing the window every time

We don't need the permutations, only how many there are with each number of inversions. So build the permutation one position at a time, and keep those counts.

What can the next value do? Inversions depend only on which values are larger. So number the values placed so far by size, from 0. The picture below adds one more value after three others.

<figure data-figure="what-it-adds"></figure>

The value at position `i` has `i` values before it. It makes one inversion with each larger one. So it adds between 0 and `i`, and each amount happens in exactly one way.

Now turn that round. To have `t` inversions after position `i`, the values before it had between `t - i` and `t`. Add up those counts from the row before. Counts below 0 don't exist, so the window starts at 0 or later.

A requirement is then simple. In the row where it ends, keep only the count it wants and set the others to 0. The orders thrown away can't come back, because later values never change an earlier total.

The picture below runs the fourth example, which wants 1 inversion up to position 2 and 3 up to position 3. Watch row 2: only one box survives, and row 3 grows from that box alone.

<figure data-figure="sums"></figure>

Nothing is missed or counted twice. Take the last value off any order and exactly one shorter order is left. Building answers from smaller ones like this is called dynamic programming.

Two slips break it. If only the last requirement is applied, `n = 3` with `[[1, 1], [2, 1]]` returns 2 instead of 1. If position `i` may add `i + 1`, then `n = 3` with `[[2, 3]]` returns 6. Only 2, 1, 0 has 3 inversions, so the answer is 1.

Let `K` be the largest count asked for. There are `n × K` boxes, and each adds up to `n` others. That is O(n² · K) time. The counts and the requirements by position take O(n + K) space.

Totals above `K` are never kept. Inversions never go down, so such an order can't meet the last requirement.

## Inversion table with a running DP

Two windows next to each other hold almost the same boxes. We were adding those boxes again every time.

Instead, make one pass over the old row and keep running totals, called prefix sums. The total up to column `t` holds the window and everything to its left. Take off the total of the part to its left, and the window is what remains.

The picture below counts the orders of three values with 3 inversions. Watch grey minus orange: that is always the sum of the blue boxes.

<figure data-figure="window"></figure>

The sums are the same as before, so the answer is correct for the same reason. In the code, `prefix[x]` is the sum of the first `x` counts. So the total up to and including `t` is `prefix[t + 1]`, and the part to take off is `prefix[low]`.

The name comes from the list of how many inversions each position adds. That list is called an inversion table, and every permutation has exactly one.

The counts grow fast, so keep them modulo 1,000,000,007. The running totals are reduced too, so the one you take off can be the larger. In C++, Java and JavaScript the remainder is then negative. Add the modulus before taking it again.

Each position takes one pass for the totals and one for the new row. That is O(n · K) time and O(n + K) space.
