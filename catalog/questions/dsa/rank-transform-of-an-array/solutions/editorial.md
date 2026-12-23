## Count the smaller distinct values

The smallest number gets rank 1. But a number's own rank depends on all the others, and repeats confuse the count.

So start with one number. Its rank is one more than the number of distinct values smaller than it. "Distinct" means each value counts once, however often it appears.

The simplest way is to work that out for every number. Read the whole list, put each smaller number in a set, and add one to the set's size. A set keeps each value once, so repeats drop out by themselves.

The picture below ranks the first example. Watch 15: three numbers are smaller, but the set holds only two values.

<figure data-figure="count-below"></figure>

Equal numbers find the same set, so they share a rank.

### Why repeats must not count

Suppose we count every smaller number instead. The picture below does that on `arr = [5, 5, 6]`.

<figure data-figure="count-repeats"></figure>

The two 5s share rank 1, so the next value should get rank 2. Counting both 5s gives it 3, and no number has rank 2.

### Cost

Each of the `n` numbers reads all `n` numbers. That is O(n²) time: 10 billion comparisons for 100,000 numbers, which is too slow. The set can hold almost every value, so it takes O(n) space.

## Sort the distinct values and number them

The slow part is finding the smaller values again for every number. Put the distinct values in order, and they are all found at once: everything smaller than a value stands before it.

So a value's place in line, counted from 1, is its rank. The picture below numbers the line for the first example. The blue values are the ones the first approach had to search for.

<figure data-figure="number-values"></figure>

Now keep those ranks in a lookup table, a map from each value to its rank. Walk the original list and replace each number with the rank stored for it.

<figure data-figure="look-up"></figure>

The answer comes out in the order of the original list, because we walk that list and not the sorted one.

### Why it is correct

When we number a value, the table already holds every smaller distinct value and nothing else. Its size plus one is exactly the rank we want. Each new value raises the rank by one, so there are no gaps.

The trap is to number every element of the sorted list, repeats included. On `[5, 5, 6]` the second 5 would then get rank 2. Remove the repeats before numbering, or skip a value that already has a rank. The Python code removes them first; the other three languages skip them.

An empty list needs no special case. There is nothing to number and nothing to look up, so the answer is empty.

### Cost

Sorting takes O(n log n) time. Numbering and looking up each take one quick step per number, so the sort decides the total. The sorted values and the table hold at most `n` entries each, which is O(n) space.
