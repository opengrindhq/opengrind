## Try every set of swaps

Each index has a choice: swap it or leave it. The hard part is that a swap can fix one list and break the other.

The simplest way is to try every set of swaps. Build the two lists for a set, then check that both last values are the largest. Keep the fewest swaps among the sets that work.

The picture below does this on the second example. Each cell of the grid is one set of swaps. The top row leaves the last pair alone, and the bottom row swaps it.

<figure data-figure="every-set"></figure>

It is correct, because no set is skipped. But each extra index doubles the number of sets. Thirty indices already make over a billion, and `n` can be 1,000. That is O(n × 2ⁿ) time, and O(n) space for the two copies.

## Try both cases for the last pair

Look at what each value has to beat. It only needs to be no larger than the last value of its list. The other values don't matter to it at all.

There are only two possible pairs of last values: the last pair as it is, or the last pair swapped. Pick one, and each list has a fixed limit. **Now every other index can be settled on its own.**

For one index, there are three outcomes:

- **It fits as it is.** Leave it, for free.
- **It fits only when swapped.** Swap it, for one swap.
- **It fits neither way.** This case is impossible.

The picture below runs both cases on the fourth example. Watch the two limits, and the swaps adding up along each row of the grid.

<figure data-figure="two-cases"></figure>

Leaving the last pair takes 3 swaps. Swapping it costs 1 at once, but only one more index then has to change. The total is 2, so that case wins.

If neither case works, the answer is `-1`. The picture below shows this on the first example. Index 0 holds 3 and 2, and one of them must go in the list that ends in 1.

<figure data-figure="no-way"></figure>

### Why it gives the fewest

The last pair is either swapped or not, so the two cases cover every possible result. Inside a case, a swap at one index changes nothing for another. So we swap an index only when it can't stay, and no set of swaps in that case can use fewer. This is a greedy choice: the cheapest option at each index gives the cheapest total.

Two mistakes are easy to make. The first is never swapping the last pair. On `nums1 = [1, 1, 5]`, `nums2 = [4, 3, 1]` that returns 2, but swapping only the last pair takes 1. The second is forgetting to count that swap, which returns 0 on the same lists.

### Cost

Each case looks at every other index once, with four comparisons. Two passes over the lists take O(n) time. We keep two limits and two counts, so the space is O(1).
