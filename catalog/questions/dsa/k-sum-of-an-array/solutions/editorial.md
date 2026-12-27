## Walk the drops in order with a min-heap

Each number can be kept or left out, so `n` numbers make 2ⁿ subsequences. With 100,000 numbers we can't list them all. Yet we only want one of the first 2,000 sums.

The simplest way is to work out every sum, sort them, and read the `k`th. With 4 numbers that is 16 sums. With 40 it is already about a trillion. We need to produce the sums in order, from the top, and stop at the `k`th.

### Start from the largest sum

The largest sum is easy: keep every positive number and leave out every negative one. Any other subsequence changes some of those choices.

Each change lowers the sum by a fixed amount. Leaving out a 4 costs 4. Putting in a -2 costs 2. The cost is always the number without its sign, its absolute value. For a zero it is 0.

The picture below works out the largest sum and the costs for `nums = [4, -2, 8, -3]`.

<figure data-figure="costs"></figure>

So every sum is the largest sum minus a set of costs. Call the total of that set a drop. Keeping all four numbers puts in -2 and -3, so its drop is 2 + 3 = 5, and its sum is 12 - 5 = 7.

A smaller drop means a larger sum. The `k`th largest sum is therefore the largest sum minus the `k`th smallest drop. A zero costs nothing, but changing it still makes another subsequence, so it stays among the costs.

### Reach every drop from a smaller one

Sort the costs. The smallest drop is 0, the empty set. After it, each drop leads to at most two more:

- **Add** the next cost after its largest one.
- **Swap** its largest cost for the next one.

The costs are sorted, so neither move can make a drop smaller. The next smallest drop is then always one that a drop we have taken leads to.

A min-heap is a structure that hands back its smallest entry quickly. Keep the waiting drops in one. Take the smallest, put in the drops it leads to, and repeat until `k` are taken. This is called best-first search.

The picture below runs it with `k = 5`. Watch the blue circles, which are the drops in the heap, and how many circles stay blank.

<figure data-figure="walk"></figure>

The search leaves the 5 waiting while it takes 3 and 4 on another branch, then comes back for it.

### Why nothing is missed or repeated

Take any set of costs and look at its largest one. If the cost just before it in sorted order is also in the set, the last move was an add. If not, the last move was a swap. A set holding only the smallest cost came from the empty one.

So each set has exactly one way in, and that way comes from a drop no larger. Following it back always ends at 0. Every set is reached once, and equal drops from different sets stay separate, as the question asks.

Both moves are needed. Without the swap, every drop has to include the smallest cost. On `nums = [3, -1, 2]` with `k = 4`, that gives -1, but the answer is 2.

Taking away one cost at a time isn't enough either. On `nums = [1, 2, 100]` with `k = 4`, it gives 103 - 100 = 3. The fourth smallest drop is 1 + 2 = 3, so the answer is 100.

The largest sum can reach 10¹⁴, so keep the sums and drops in 64 bits.

### Cost

Sorting takes O(n log n) time. Each of the `k` rounds takes one drop out and puts at most two in, and the heap never holds more than about `k` entries. That adds O(k log k), for O(n log n + k log k) in all. The costs and the heap take O(n + k) space.
