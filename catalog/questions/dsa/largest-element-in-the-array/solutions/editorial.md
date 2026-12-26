## Sort, then take the last

The largest value could be at any position, and the array gives no clue where.

One way to find it is to sort. In a copy sorted from smallest to largest, no value is larger than the one after it. So the last value is at least as large as all the others.

The picture below does this on the first example.

<figure data-figure="sort-copy"></figure>

This is correct, but it does more than we asked for. It finds a place for every value, and we read only one of them.

Sort a copy, not the array you were given. The caller may still need the original order.

### Cost

Sorting takes O(n log n) time, and the copy takes O(n) space.

## One pass with a running maximum

To find the largest, we don't need the other values in order. We only need to know that each of them has lost.

So keep one value: the best so far. An element that isn't larger than the best can be forgotten. The best is already in the array and is at least as large.

Start with the first element as the best. Then read each later element once. If it is larger than the best, it becomes the new best. Otherwise nothing changes.

The picture below runs this on the first example, `[4, -2, 7, 7, 0]`. The blue line marks the best so far. Watch what makes it move, and what happens at the second 7.

<figure data-figure="rising-line"></figure>

This is called a running maximum: the largest value of the part read so far.

### Why it's correct

After each step, the best is the largest of the elements read. That is true at the start, when we have read one element. Each new element either beats the best and replaces it, or doesn't and changes nothing. So it stays true, and at the end the elements read are the whole array.

### The near-misses

**Starting at zero.** It looks harmless to write `best = 0`. But zero may not be in the array. The picture below runs that version on `[-3, -8, -1]`.

<figure data-figure="zero-start"></figure>

It returns 0, but the answer is -1. Starting from the first element avoids this, because the best is then always a real element. The array has at least one, so there is always a first element to take.

**Skipping an element.** The first element is already the best, so the loop starts at position 1. If it starts at position 2, one element is never compared. On `[2, 9, 4, 1]` that version returns 4, but the answer is 9.

### Cost

Each element after the first is compared once, so this is O(n) time. You can't do better, because an element you never read could be the largest. We keep one value however long the array is, so it is O(1) space.
