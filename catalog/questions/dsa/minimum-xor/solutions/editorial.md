## Check every pair

A small XOR needs two numbers that agree in their high binary places. Looking at one number doesn't tell you where its best partner is.

The simplest way is to try them all. XOR every two positions and keep the smallest result.

The picture below walks the fourth example, `nums = [7, 12, 8, 3, 14]`. The grid has a cell for each pair, and each step fills one.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 100,000 numbers make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow.

## Compare neighbours in sorted order

It would be much cheaper to XOR each number with only the next one in the list. The picture below tries that on the same numbers, in the order given.

<figure data-figure="input-order"></figure>

It returns 4, but the answer is 2. The best pair, 12 and 14, sits far apart in the list. The order given says nothing about which pairs are worth checking.

Increasing order does. Take any three numbers in increasing order. The picture below finds the first place, from the left, where the two outer numbers differ. Watch which one the middle number agrees with there.

<figure data-figure="middle-number"></figure>

The two outer numbers have a 1 in that place of their XOR. The middle number has the same digit as one of them, so that closer pair has a 0 there. Above that place, both XORs have only zeros. So the closer pair has the smaller XOR.

That means a pair with a number between its two is never needed. Only neighbours are left. So sort a copy of the list and XOR each number with the next one.

In the picture below, watch the grid. Each step fills one cell on its edge and crosses out the rest of the row.

<figure data-figure="neighbours"></figure>

Four checks settle all ten pairs. The smallest, 2, comes from 12 and 14.

### Why nothing is missed

Take any pair that isn't made of neighbours. A number between the two makes a closer pair with one of them, and its XOR is no larger. If that pair isn't made of neighbours either, repeat. The pairs keep getting closer, so this ends at two neighbours.

Equal numbers land next to each other, and their XOR is 0. So keep repeated values: on `nums = [7, 7, 20]`, removing the second 7 gives 19 instead of 0.

A small difference is not the same as a small XOR. In the walk above, 7 and 8 are only one apart, but they differ in all four places, so their XOR is 15. Compare the XORs of all the neighbours, not their differences.

### Cost

Sorting takes O(n log n) time. The pass over the neighbours makes `n - 1` checks, which is O(n), so the sort decides the total: O(n log n). The sorted copy takes O(n) space, and it leaves the caller's list unchanged.
