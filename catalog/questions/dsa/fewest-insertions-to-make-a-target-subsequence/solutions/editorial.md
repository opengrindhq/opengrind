## Longest common subsequence table

Some values of `target` are already in `arr`, but perhaps in the wrong order. We don't know which ones to keep.

Turn the question round. Every value of `target` is either kept where it stands in `arr` or inserted. So the fewest insertions means keeping the most values. The kept values appear in both lists, in the same order. The longest such list is called the longest common subsequence.

Build it from smaller answers. Read `arr` one value at a time. For each beginning of `target`, store the most values that can stay so far.

When the value read equals the last value of that beginning, keep it. That adds one to the answer for the beginning without it, one row up. When they differ, one of the two is not used. Take the larger of the cell above and the cell to the left.

The picture below fills the table for `target = [6, 2, 8]` and `arr = [2, 5, 6, 8, 6, 2]`. Watch the green cell: it is always one more than the purple one.

<figure data-figure="shared"></figure>

Only the last row is needed to fill the next, so the space is O(m), for `m` values in `target`. The time is O(n · m), for `n` values in `arr`. With 100,000 values in each, that is 10 billion cells, which is too slow.

## Longest increasing run of target places

The table ignores one fact: the values in `target` are distinct. So each value of `arr` has at most one place in `target`, and a hash map finds it in one step.

Write that place under each value of `arr`. Kept values must follow the order of `target`, so their places must rise. The picture below writes the places for the same lists.

<figure data-figure="places"></figure>

Now the question is about one list of numbers: how long is its longest strictly increasing subsequence?

Of two runs of the same length, the one that ends at the smaller place is better. Any later place that can follow the other can follow it too. So for each run length, keep only the smallest end. The code calls this list `tails`.

These ends rise from left to right. For a new place `p`, a binary search finds the first end not smaller than `p`. The end before it is smaller, so `p` can follow that run. Write `p` at the spot found. If every end is smaller than `p`, append it: a longer run exists.

The picture below does this for every place. Watch the purple end: it gets lower, stays equal, or adds a new length.

<figure data-figure="ends"></figure>

### Why it is right

The list grows only when `p` follows a real run of the longest length. So its length is never too large. It is never too small either. Take any rising run of places: the end kept for each length is never above that run's place, so the run's next place always reaches one length further.

The ends need not form one run together. Only how many there are matters.

### The trap

A repeated value has the same place each time, and `target` needs it only once. So the run must rise strictly.

On `target = [4, 9, 6]` and `arr = [9, 9, 4, 6, 6]`, the places are 1, 1, 0, 2, 2. A search for the first end larger than `p` lets equal places join. It finds a run of 4 places in a list of 3 and returns -1. The answer is 1. Searching for the first end not smaller than `p` writes an equal place over itself.

### The cost

Building the map takes O(m) time. Each value of `arr` does one lookup and one binary search over at most `m` ends. So the time is O(m + n log m). The map and the ends each hold at most `m` entries, so the space is O(m).
