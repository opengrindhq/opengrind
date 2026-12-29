## Count each value again

When you read a value, you can't tell yet whether it repeats. Its copy may be at the far end of the list.

The simplest way is to go and look. Take the positions from the front. For each one, read the whole list and count its value. Return the first value whose count is 1. If there is none, return -1.

The picture below runs this on the first example. Blue marks every copy of the value being counted.

<figure data-figure="count-again"></figure>

It is correct, because each count is exactly what the question asks about. But every position tried reads all of `nums`. With 100,000 values that can be 10 billion reads. That is O(n²) time and O(1) space.

Look at the two positions that hold 4. Both got a count of 2, and the second count taught us nothing new.

## Count, then scan in order

A value's count is the same from every position that holds it. So count every value once, before choosing anything.

Where do the counts go? Values can be as large as a billion, so a list with a slot for each possible value would be huge. Use a hash map instead: a table that finds an entry by its key. Here the key is a value from the list, and the entry is its count. Only values that are in the list take up room.

1. Read `nums` once. For each value, add 1 to its count.
2. Read `nums` again from the front. Return the first value with a count of 1.
3. If the second pass reaches the end, return -1.

The picture below runs both passes on the same list. Watch the blue counts in the first pass. Two of them turn orange when a second copy arrives, so choosing early would have been wrong.

<figure data-figure="count-then-look"></figure>

The second pass never searches for a copy. One look at a count settles each position.

When every value repeats, the second pass finds nothing to return. The picture below shows that pass on the second example.

<figure data-figure="none-left"></figure>

### Why it is correct

After the first pass the counts are final. A count of 1 means the value is at this position and nowhere else. The second pass goes from the front and stops at the first such value. Every position before it was ruled out, so none can be earlier.

### The traps

- **Checking only the neighbours.** In `[1, 2, 1]`, the first 1 has no 1 beside it. But there is another at the end, so the answer is 2, not 1.
- **Reading the counts in value order.** In `[8, 1]`, both values appear once. The smallest is 1, but 8 comes first in the list, so the answer is 8.
- **Removing a value when it repeats.** Suppose you keep a set of values, add a new one and remove it when it comes again. A third copy then puts it back. In `[2, 2, 2, 2, 1, 1, 1, 3]` that returns 1, but the answer is 3.

### Cost

Each pass reads every value at most once. Adding to a count or looking one up takes constant time on average, so the time is O(n). The hash map holds one count for each different value. All `n` may be different, so the space is O(n). Keeping one count for each kind of item is called frequency counting.
