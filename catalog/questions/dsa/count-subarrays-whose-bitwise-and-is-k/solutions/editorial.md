## Check every subarray

The bitwise AND of some values keeps a bit only when every value has it. We can't tell by looking which subarrays come out as `k`. So the simplest way is to work out the AND of each one.

Pick a start. Make the subarray one value longer at a time, and keep its AND in `acc`. Taking in a value is one operation: `acc &= nums[end]`. Add one to `total` each time `acc` equals `k`, then move to the next start.

The picture below does this for `[7, 12, 6, 14]` with `k = 4`. The grid has a cell for every subarray, and the green cells are the ones we count.

<figure data-figure="every-subarray"></figure>

This is correct, because no subarray is skipped. But `n` values make `n × (n + 1) / 2` subarrays. For 100,000 values that is about 5 billion. The time is O(n²), which is too slow, and the space is O(1).

Yet the same few numbers fill most of that grid. We should be able to count them in groups.

## Distinct ANDs ending at each position

Look at one column of the grid: all the subarrays that end at the same position. Read the last column from the bottom up, and the ANDs are 14, 6, 4 and 4. The picture below shows them in binary.

<figure data-figure="last-column"></figure>

**Making a subarray longer never turns a bit on.** So the AND either stays the same or loses at least one bit. A value up to 10⁹ has at most 30 bits, so the AND can change at most 30 times. However many subarrays end at a position, they give at most 31 different ANDs, and equal ones sit next to each other.

So we don't need the subarrays themselves. For each different AND, keep one pair: the value, and how many subarrays give it.

The pairs for the next position come from these. A subarray that ends at the current value `x` is one of two things:

- `x` alone, which is a new pair `(x, 1)`
- a subarray that ended one position earlier, with `x` added, so its AND is the old value AND `x`

After that, two neighbours may hold the same value. Merge them into one pair and add their counts. Then add the count beside `k`, if there is one, to `total`.

The picture below runs this on the same values. Each box is a pair, and the blue box is `x` alone. Watch the 6 arrive: 12 turns into 4, so two boxes become one with a count of 2.

<figure data-figure="carry-counts"></figure>

### Why nothing is missed

Every subarray ends somewhere, and it is counted in exactly one pair when we reach that position. Merging is safe. Two subarrays with the same AND, both ending here, still match after any later value is added to both.

The count is what makes this work. Dropping a repeated AND without adding its count loses subarrays. On `[7, 7, 7, 7]` with `k = 7`, that mistake returns 4, one for each end. The answer is 10.

The total can pass 5 billion, more than 32 bits can hold. In C++ and Java it must be a `long long` or a `long`.

### Cost

Let C be the largest value, so it has about log C bits. Each of the `n` values is ANDed into at most 31 pairs, so the time is O(n log C). Only the pairs for one position are kept, so the space is O(log C).
