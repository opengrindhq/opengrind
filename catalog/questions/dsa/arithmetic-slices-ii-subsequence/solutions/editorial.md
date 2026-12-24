## Try every subset

We don't know which values belong to a slice, how many it has, or what its step is. Values may be skipped, so a slice can be spread across the whole list.

The simplest way is to check every set of three or more positions. Keep the values at those positions, in order. If the steps between them are all equal, count the set.

The picture below does this on `[1, 3, 5, 7]`. Each row is one set of positions.

<figure data-figure="every-set"></figure>

It is correct, because every slice is one of these sets, and each set is checked once. Two equal values sit at different positions, so they are counted apart, as the task asks.

But each value can be kept or dropped, so `n` values have about 2ⁿ sets. Thirty values already have over a billion. Checking one takes up to `n` steps, so this is O(2ⁿ · n) time and O(n) space.

## Count runs ending at each pair

The last row of that picture checked 1, 3, 5 again before it reached the 7. If we remember what ends at the 5, the 7 only has to join it.

Call two or more values in equal steps a run. A slice is then a run of three or more. A new value can join every run that ends at an earlier value, as long as the step stays the same.

The picture below shows this on `[5, 6, 6, 7, 8]`. Four runs end at the 7 with a step of 1. The 8 joins all four, and each becomes a slice.

<figure data-figure="one-more"></figure>

We never need to list those runs. Their number is enough. So for each position, keep how many runs end there with each step.

Now take each pair of positions, `j` before `i`:

- The step is `nums[i] - nums[j]`. Read how many runs end at `j` with that step. All of them become slices, so add that number to the answer.
- At `i`, add those longer runs, plus 1 for the pair itself. The pair isn't a slice, but a later value can make it one.

Watch the row for step 1 in the picture below. The 7 joins each 6 in turn, and its box grows to 4. Then the 8 adds all four slices with one read.

<figure data-figure="runs-ending-here"></figure>

In the code, each position keeps its boxes in a hash map from step to count, so only steps that occur take space. Building each count from smaller ones like this is called dynamic programming.

### Why nothing is missed or counted twice

Every slice has one last value and one value just before it. So it is counted at that pair of positions, and at no other. By then the box at `j` is final, because positions are filled from left to right.

The boxes belong to positions, not to values. If the two 6s shared one box, runs through one would be mixed with runs through the other. On `[5, 5, 5]` that mistake returns 2, but the answer is 1.

The pair's extra 1 matters too. Without it every box stays at 0, and so does the answer.

### Steps can be wide

The values fill a 32-bit integer, so the step between two of them can need more. Keep steps in 64 bits. On `[-2147483648, 2147483647, 2147483646]`, both steps wrap round to -1 in 32 bits. They look equal, and a slice is counted that doesn't exist.

### Cost

Each pair of positions does one read and one write of a hash map, which is O(n²) time. For 1,000 values that is about 500,000 pairs. A position holds at most one box for each earlier position, so the space is O(n²).
