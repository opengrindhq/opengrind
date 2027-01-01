## Check every pair

A sum of two values is easy to test. The hard part is that there are so many sums.

The simplest way is to try them all. Add each value to every later one, and count the sums that are multiples of `k`.

The picture below runs this on the last example, `arr = [7, 10, 12, 5, 13]` with `k = 5`. The grid has a cell for every pair: the row is the earlier value, the column the later one. Each step fills in one sum, green when it counts.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 200,000 values make about 20 billion pairs. That is O(n²) time and O(1) space, which is too slow. We need a way to settle many pairs at once.

## Tally remainders

Take 12 and 13, with `k = 5`. 12 is two fives with 2 left over. 13 is two fives with 3 left over. The fives can't change whether the sum is a multiple of 5. Only the leftovers matter, and 2 + 3 makes one more five.

What is left over is the remainder. Every remainder is smaller than `k`, so two of them add up to less than `2k`. The only multiples of `k` they can reach are 0 and `k`. So a value with remainder `r` needs one exact remainder from its partner:

- `k - r`, when `r` is not 0
- 0, when `r` is 0

The code writes both cases as `(k - r) % k`.

Now 13 doesn't need to be added to each value before it. It asks one question: how many earlier values leave remainder 2? A tally of the remainders seen so far answers in one look.

Walk the list once. For each value:

1. Work out its remainder and the remainder it needs.
2. Add the tally's count for the needed remainder to the total.
3. Count this value's own remainder in the tally.

The picture below runs this on the same list. Watch the grid: each look settles a whole column, however many pairs are in it. In the last step, 13 finds both values that leave 2 at once.

<figure data-figure="tally"></figure>

A tally that finds a count by its key like this is kept in a hash map.

### Why nothing is missed

Every pair has an earlier value and a later one. When the later one looks, the earlier one is already in the tally. So each pair is counted exactly once, at its later value.

The order matters. If a value joined the tally before its look, it could pair with itself. On `arr = [0, 5, 10]` with `k = 5`, that mistake returns 6, but the answer is 3.

Remainder 0 is the other trap. Without the last `% k`, a multiple of `k` looks for remainder `k`, which no value leaves. On the same list, that returns 0.

### Cost

Each value takes one look and one update. Both take constant time on average, so this is O(n) time. The tally holds at most one entry per value, and at most `k` different remainders, so it is O(min(n, k)) space.

The total can pass 19 billion when every pair counts, so C++ and Java need a 64-bit integer for it.
