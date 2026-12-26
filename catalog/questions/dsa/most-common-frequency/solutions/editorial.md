## Count each value by scanning

The list holds values, but the answer is a count. So we need every value's count before we can look for the answer.

The simplest way takes one distinct value at a time and scans the whole list for it. The picture below does this for `[1, 1, 2, 2, 3]`. Watch how many boxes each scan reads only to skip them.

<figure data-figure="scan-each-value"></figure>

The counts are 2, 2 and 1. Now do the same to the counts: for each different count, scan them and see how many values have it. We call that number the count's tally. Two values have count 2, so its tally is 2. Count 1 has a tally of 1. The answer is 2.

With `n` numbers and `d` distinct values, this makes `d` scans of `n` numbers, so it takes O(n × d) time. Values here go up to 40, so there are at most 40 scans. That is fast enough. The counts take O(d) space.

## Count with two maps

The scans are slow because each one looks for a single value and skips the rest. One reading is enough if every number adds one to its own value's entry. A hash map does that: it goes from a value straight to its count.

Then comes the main idea. **The answer is a count, so the counts are a new list, and we count that list the same way.** A second map holds each count's tally.

The picture below runs this on `[4, 4, 6, 6, 9, 9, 1, 1, 1, 3]`. Watch the values turn blue when the count they share is read.

<figure data-figure="count-the-counts"></figure>

The biggest count is not the answer by itself. On `[3, 3, 3, 1, 2]` the biggest count is 3, but only one value has it. Two values have count 1, so the answer is 1.

### Ties

On a tie, the smallest count must win. So we read the counts from smallest to largest, and replace the best only when a tally is strictly larger. The next picture runs `[5, 5, 5, 7, 7, 9]`, where all the tallies are equal.

<figure data-figure="tie-smallest"></figure>

Replacing the best on an equal tally breaks this. On `[10, 20, 30, 30, 40, 40]`, counts 1 and 2 both have a tally of 2. The answer is 1, but that mistake returns 2.

### Why it's correct

The first map gives every distinct value its exact count. The second adds one for each value, so every tally is exact too. We read every count, so the largest tally can't be missed. Among equal tallies we meet the smallest count first, and no later tie replaces it.

A list with one distinct value needs no special case. `[7, 7, 7, 7]` has a single count, 4, and that is the answer.

### Cost

Each number updates the first map once, and each distinct value updates the second map once. That is O(n) time on average.

Sorting the counts doesn't change this. For `k` different counts, the list needs at least 1 + 2 + ... + `k` numbers. So `k` stays small, and sorting `k` counts takes less time than reading the list.

The maps hold at most one entry for each distinct value. That is O(n) space if every number is different, and at most 40 entries here.
