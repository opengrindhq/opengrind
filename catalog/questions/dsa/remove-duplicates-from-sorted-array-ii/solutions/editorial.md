## Count the earlier copies

The hard part is knowing how many copies we have already kept. A 5 arrives. Is it the second one, which may stay, or the third?

The simplest way is to count. For each value, look at every value before it in `nums` and count the equal ones. With fewer than two, add the value to a new list, `kept`. Otherwise it is extra, so skip it.

The picture below walks `nums = [5, 5, 5, 5, 8, 8, 9]`. The grid has a column for each value and a row for each value before it. A blue cell found two different values, an orange one two equal values.

<figure data-figure="count-all"></figure>

It is correct, because the first two copies of a value have fewer than two before them, and later copies don't. It would even work on an unsorted list. But the columns keep growing: seven values took 21 comparisons, and 30,000 values take about 450 million. That is O(n²) time, and O(n) space for the new list.

## Compare with the value two back

We haven't used the sorted order yet. In a sorted list, copies of a value sit together. We add values in order, so `kept` is sorted too.

So if two copies of a value are already kept, they are the last two values of `kept`. We don't need to count them. The value two back, `kept[-2]` in Python, answers the question:

- **It is equal.** The value after it lies between two equal values of a sorted list, so it is the same. Two copies are kept, so skip this one.
- **It is different.** Then two copies can't be there. Add this one.

The picture below runs this on the same list. Watch the second 8. The last value kept is an 8 too, but the value two back is a 5, so the 8 stays.

<figure data-figure="two-back"></figure>

Counting made 21 comparisons on this list. This makes five.

### Fewer than two kept

At the start there is no value two back. The first two values always stay, so the code checks the length of `kept` before it reads `kept[-2]`. On `nums = [4]`, that check is all that runs.

### Why not the last value kept?

Checking one place back looks natural, but it only says that one copy is there. It can't tell one copy from two. The picture below runs that version on `nums = [7, 7, 8, 8, 8]`.

<figure data-figure="one-back"></figure>

It returns `[7, 8]`, but the answer is `[7, 7, 8, 8]`.

### In place

You may be asked to change `nums` itself. One position reads each value, and a second marks where the next kept value goes. That is two pointers moving the same way. The front of `nums` now plays the part of `kept`.

Compare with the value two places before the writing position, not the reading one. Values behind the reading position may already be overwritten. On `[-3, -3, 0, 0, 0, 4, 4, 9]`, that slip loses the second 4.

### Cost

Each value is read once and compared at most once, so this is O(n) time. Besides the list it returns, the code stores only a few values, so the extra space is O(1).
