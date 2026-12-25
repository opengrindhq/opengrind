## Extend every run from every start

Many runs share the same OR, and we can't tell which ones by looking. The simplest way is to work out every OR and drop the repeats.

Pick a start. Make the run one element longer at a time, and keep its OR in `acc`. Adding an element takes one operation: `acc |= arr[end]`. Put every OR in a set, which holds each value once. Then move to the next start.

The picture below does this for `[4, 1, 1, 2]`. The grid has a cell for every run. Watch how many cells turn orange, because their value was seen before.

<figure data-figure="every-run"></figure>

This is correct, because no run is skipped. But a list of `n` elements has `n × (n + 1) / 2` runs. For 50,000 elements that is about 1.25 billion, so the time is O(n²), which is too slow. We need to do less work without losing a value.

## Keep the distinct ORs of the runs ending here

Look at one column of that grid: all the runs that end at the same position. Read the last column from the bottom up, and the ORs are 2, 3, 3 and 7. The picture below shows them in binary.

<figure data-figure="last-column"></figure>

**Making a run longer never turns a bit off.** So the OR either stays the same or gains at least one new bit. A number up to 10⁹ has at most 30 bits, so the OR can change at most 30 times. However many runs end at a position, they give at most 31 different values.

That makes a column cheap to keep, if we can get it without looking at every run. We can get it from the column before. A run that ends at the current number `x` is one of two things:

- a run that ended one position earlier, with `x` added, so its OR is the old value OR `x`
- `x` alone

So keep one small set, `ending_here`. For each `x`, OR it into every value of the set, add `x`, and drop repeats. Then add those values to `everything`.

The picture below runs this on the same list. The blue number is `x`. The arrows show what `x` turns each kept value into, and the blue box at the end is `x` alone. Watch the second 1 arrive: the same value turns up twice, and one copy goes.

<figure data-figure="carry-values"></figure>

### Why nothing is missed

Every run ends somewhere, and its OR is in `ending_here` when we reach that position. Dropping a repeat is safe. Two runs with the same OR, both ending here, will still match after any later number is added to both.

Two shortcuts break this. Both forget some of the runs:

- **Counting only the runs that start at the first element.** On `[1, 2, 3]` that finds 1 and 3, and returns 2. The answer is 3, because the 2 alone is a run too.
- **Returning the size of `ending_here` at the end.** On `[2, 4, 8]` the last set is 8, 12 and 14, so that returns 3. The answer is 6. The values 2, 4 and 6 come from runs that end earlier.

### Cost

Let V be the largest value, so it has about log V bits. Each of the `n` elements is ORed into at most 31 values, so the time is O(n log V). In the worst case `everything` keeps every one of those values, so the space is O(n log V) too. For 50,000 elements that is at most about 1.5 million values, not 1.25 billion runs.
