## Try every order

The values are fixed, but where each one goes is up to you. Moving one value changes two gaps, so it is hard to see which order wins.

The simplest way is to try them all. For each order, add up `(a[i] - i)^2` over the positions, and keep the largest total.

The picture below does this for the values 2, 9 and 4. Watch how much the total changes between orders.

<figure data-figure="every-order"></figure>

It is correct, because no order is skipped. But `n` values have `n!` orders, and each takes `n` steps to add up. Ten values already have 3,628,800 orders. That is O(n! × n) time and O(n) space, far too slow for 10,000 values.

## Swap neighbours while it helps

Why does one order beat another? Expand one square:

`(value - position)^2 = value^2 - 2 × value × position + position^2`

Every order uses the same values and the same positions. So the squared values add up to the same amount every time, and so do the squared positions. Only `value × position` can change, and it is subtracted twice. **The total is largest when the sum of `value × position` is smallest.**

Now look at two neighbours where the larger value sits later. Swap them. The larger value moves one position down, and the smaller one moves one position up. So the sum falls by their difference, and the total rises by twice that.

The picture below starts from the order given in the fourth example. Each step checks one pair of neighbours. Watch the total: it rises with every swap and never falls.

<figure data-figure="swap-up"></figure>

After a swap we go back one pair, because the value that moved has a new neighbour.

It stops when no larger value sits right after a smaller one. Then the values run from largest to smallest, whatever order we started from. So every order can be swapped into this one without the total ever falling, and no order beats it.

There are up to `n(n - 1) / 2` swaps, one for each pair in the wrong order. That is O(n²) time. The copy of the values takes O(n) space.

## Largest values at the smallest indices

The swaps always end in the same place: largest first. So don't make them one by one. Sort the values from largest to smallest, then add up the squared gaps once.

The picture below places the same four values. Each step gives the next position the largest value left. The grid on the right shows the places this rules out.

<figure data-figure="largest-first"></figure>

The gaps are 9, 5, 2 and -1. The last one is negative, which is fine: its square is 1. The total is 111, the same as the swaps reached.

### Why nothing is missed

Take any order with a smaller value somewhere before a larger one. Swapping the two lowers the sum of `value × position`, so the total rises. Only the order from largest to smallest has no such pair. Equal values can trade places freely, and the total stays the same.

### Traps

Sorting from smallest to largest does the opposite. It makes the sum of `value × position` as large as possible. On `[2, 9, 4]` it gives 62, but the answer is 90.

Giving each position the value farthest from it also fails. On `[1, 3, 2, 3]`, position 2 would take the 1, because the 2 has no gap there at all. That leaves the 2 for position 3, and the total is 15. The answer is 17.

The total can reach about 10^14. In C++ and Java, keep the gap and the total in a 64-bit integer.

### Cost

Sorting takes O(n log n) time, and the pass after it takes O(n). The sorted copy takes O(n) space. The C++ and Java code sorts the list in place instead.
