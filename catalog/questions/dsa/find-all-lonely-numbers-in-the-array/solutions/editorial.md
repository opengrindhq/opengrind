## Scan the whole array for every number

A number can't tell that it is lonely by looking at itself. A copy, or a number one away from it, may sit anywhere in the array.

The simplest way is to read everything, once for each number. Take a number `x` and read all of `nums`. Count the copies of `x`, and count the items equal to `x - 1` or `x + 1`. If there is one copy and nothing touching it, `x` is lonely.

The picture below runs this on the fourth example, `[7, 3, 9, 6, 3, 1]`. Notice how far apart 7 and 6 are. Being one apart in value has nothing to do with being side by side in the array.

<figure data-figure="scan-again"></figure>

This is correct, because every number is compared with the whole array. But six numbers already needed six full reads. For 100,000 numbers, that is 100,000 reads of 100,000 items, or 10 billion comparisons. That is O(n²) time. Apart from the answer, it stores only a few numbers, so the space is O(1).

## Count the values, then check the neighbours

Each of those reads asks the same kind of question: how many times is this value in the array? For a number `x` we need that count for three values: `x`, `x - 1` and `x + 1`.

So read the array once and write every count down. After that, each question is a single look at the counts, not another read.

A hash map does this. It stores a count under each value and finds it in constant time on average. A value that was never counted has no entry, which tells us it is missing.

Watch the first pass fill the counts below. Then watch the second pass check each value and the two boxes beside it. The picture draws the counts along a line of numbers, so the neighbours are easy to see. The map itself keeps no such order, and doesn't need one.

<figure data-figure="count-then-check"></figure>

### Why it's correct

When the second pass starts, every item has been counted. So a count of one really means one copy, and a missing entry really means the value is nowhere in the array. Those are exactly the two rules for a lonely number. Each different value is checked once, so none is skipped or returned twice.

### Where near misses go wrong

- **Deciding during the first pass.** In the fourth example, 7 comes first and looks lonely. The 6 comes three places later. Finish counting before you decide.
- **Keeping only which values are present.** A set forgets repeats. On `[6, 20, 6]` it returns 6 as well as 20, but 6 appears twice.
- **Deleting a value that fails.** Once 7 is out, it still sits in the array beside 6. Delete its count and 6 looks lonely.

In C++, look up a neighbour with `count`, not with `counts[below]`. Square brackets add a missing key to the map, here while we are looping over it.

### Cost

The first pass does one update per item. The second does at most three lookups for each different value. Together that is O(n) time on average. The map holds at most one entry per item, so the space is O(n).
