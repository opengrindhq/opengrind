## Try every split

A repeated value only costs you when both copies land in the same part. Put a cut between them, and the value counts twice. But there are only `k - 1` cuts, and each one you place changes what the others can do.

The simplest way is to try them all. Let the first part end after any value. Then ask the same question about the values that are left, with one part fewer. The total is the first part's score plus the best total for the rest.

The picture below does this for the fourth example. Each box is a question: where do the remaining values start, and how many parts are left? Watch for the box that comes up twice.

<figure data-figure="every-split"></figure>

It is correct, because every split is one way through the tree. A part always leaves at least one value for each part after it, so no part is empty.

But each of the gaps between values is either cut or not. A hundred values have 99 gaps, and with about 50 parts that is more than 10²⁸ splits. The time is up to O(n × 2ⁿ). The space is O(n), for the calls and the sets of values seen.

## Distinct counts with a table over prefixes

The two orange boxes had the same answer. The best total for some values doesn't depend on how the other values were cut. So work it out once, and keep it.

First, score every block. Fix a start, take in one value at a time, and keep a set of the values seen. The score goes up only when a value is new. So each longer block costs one step, not a fresh count.

<figure data-figure="block-scores"></figure>

Now build the split from the front. Let a box hold the best total for the first `i` values in some number of parts. The newest part is the last few of them, from some position `start`. The values before `start` are then cut into one part fewer, and that total is already in a box.

So each start gives a sum of two known numbers: the box for the first `start` values, and the score of the block from `start` on. Try every start and keep the largest sum.

The picture below fills the boxes for the fourth example. In the upper table, each column is one start for the newest part. The winning start has its part in orange. The purple box is the total for the values before it.

<figure data-figure="one-part-more"></figure>

The answer is 4. The last part starts at position 3, on top of 3 values in 2 parts for 3. That 3 came from starting the second part at position 1. So the parts are `[8]`, `[8, 6]` and `[6]`.

The first `i` values are called a prefix. Saving the answers for shorter prefixes and building on them is dynamic programming.

### Why nothing is missed

The newest part must start somewhere, and every start is tried. For each start, the values before it already have their best total, because their box is final. So no better split can exist.

### Traps

- **Cutting at the first repeat.** It looks safe to grow a part until a value comes back, then cut. On `first-repeat-trap`, `[1, 1, 2, 3, 2, 3]` in 2 parts, that spends the only cut between the two 1s and scores 1 + 3 = 4. Cutting after the first 3 separates both later repeats: 3 + 2 = 5.
- **Equal lengths.** On `even-split-trap`, `[1, 1, 2, 3, 4, 5]` in 2 parts, halves score 2 + 3 = 5. Cutting after the first 1 scores 1 + 5 = 6.
- **Changing one row in place.** The row for a new part must read the row for one part fewer. If you overwrite a single row from left to right, one round can add several parts. On `whole-row`, with 1 part allowed, that returns 4 instead of 3.

### Cost

Scoring the blocks takes O(n²) steps. Then there are `k × n` boxes, and each tries up to `n` starts. That is O(k × n²) time, about half a million starts at the limits. The grid of block scores takes O(n²) space.
