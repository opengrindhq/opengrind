## Add up each range when asked

One sum is easy. The hard part is that thousands of sums are asked of the same list, and their ranges overlap.

The simplest way is to keep the list and do nothing until a query comes. Then loop from `left` to `right`, adding as you go.

The picture below runs the first example, one call per step. Each row is one query, and a tinted number is one addition. Watch a column fill more than once: that number is being added again.

<figure data-figure="every-range"></figure>

It is correct, because each query reads exactly its own range. But one query can take O(n) time. At the limits that is 10,000 queries over 10,000 numbers, about 100 million additions. It needs O(1) space beyond the list it keeps.

## Stored running totals

The list never changes, so a sum worked out once stays right. We can't cheaply store the sum of every range: 10,000 numbers have about 50 million ranges. But ranges that start at the front are few, one for each place to stop. It turns out those are enough.

Let `totals[k]` be the sum of the first `k` numbers, which are the ones before index `k`. The first entry, `totals[0]`, is 0, since nothing comes before index 0. Each later entry is the one before it plus one more number.

The picture below builds the list once, when the object is made. Each total sits under the number it stops just before.

<figure data-figure="build"></figure>

Now take a query. The total up to `right` holds the range we want, plus everything before `left`. That extra part is a stored total too. Subtract it, and only the range is left:

`sum_range(left, right) = totals[right + 1] - totals[left]`

The picture below answers the same three queries. Watch the orange numbers: they are counted in one total and taken away by the other.

<figure data-figure="subtract"></figure>

The first approach made ten additions for these three queries. This one makes six while building, then one subtraction for each query. These stored totals are called prefix sums.

### Why it's correct

Every number before `left` is in both totals, so it cancels. Every number from `left` to `right` is only in the larger total, so it stays. Numbers after `right` are in neither. Negative numbers change nothing, since adding a number and taking it away always cancels.

The index `right + 1` matters. `totals[right]` stops just before `right`, so using it leaves out the last number. On the list `[-100000]`, that gives 0 for the only range.

The other trap is leaving out the 0 at the front. The picture below runs that mistake on `[4, 6, 1, 9]`.

<figure data-figure="no-zero"></figure>

Python quietly reads the last entry at index -1. Other languages read outside the list, which may stop the program. With the 0 stored, a range from the front needs no special case.

### Cost

Building goes through the list once, so it is O(n) time. Each query is two reads and one subtraction, so it is O(1). The totals take O(n) space, one entry more than the list.
