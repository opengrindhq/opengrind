## Scan b for each element

Each number `x` in `a` needs its own count, and `b` comes in no order. So one look at `b` can't tell how many of its values are at most `x`.

The simplest way is to read all of `b` for each `x`. Count a value when it is less than or equal to `x`. The picture below does this for the second example.

<figure data-figure="read-all"></figure>

It is correct, because every value is compared with every `x`. It has to read to the end, too. Stopping at the first value above `x` looks like a saving, but a smaller value may come later. With `a = [4]` and `b = [9, 1, 2]`, that stops at 9 and returns 0. The answer is 2.

With `n` numbers in `a` and `m` in `b`, this takes O(n × m) time. For 100,000 of each, that is 10 billion comparisons, which is too slow. Beyond the answer it needs O(1) space.

## Sort b, then search it

Sorting `b` doesn't change any count, because the same values are there. It does change where they sit. The picture below draws the same rows again with `b` sorted. Watch the green cells, which are the values at most `x`.

<figure data-figure="green-first"></figure>

Green always comes first. Once one value is above `x`, every value after it is at least as big, so it is above `x` too. The count is just how long the green part is. We only have to find where it stops.

### Find where green stops

The count is somewhere from 0 to `m`. Look at a value near the middle of the ones we don't know yet.

- If it is at most `x`, it is green, and so is everything before it. The count can't be smaller than that.
- If it is above `x`, it is grey, and so is everything after it. The count can only include values to its left.

Either way, about half of the possible counts are gone. In the code, `lo` and `hi` are the smallest and largest counts still possible. The picture below runs this on the first example, whose `b` is already sorted.

<figure data-figure="count-search"></figure>

Halving what is left like this is called binary search. The place where it ends, just past the last value at most `x`, is called the upper bound.

### Why it's correct

A count is crossed out only when a value proves it wrong. So the right count is always between `lo` and `hi`. When the two meet, it is the only one left.

The two ends need care. When every value of `b` is above `x`, the count is 0, as in the third example. When every value is at most `x`, the count is `m`. So `hi` starts at `m`, not at the last position.

### The trap

A value equal to `x` counts, so the test is `<=`. With `<`, the search stops before the equal values. For `a = [7]` and `b = [7]` it returns 0, but the answer is 1.

Sort only `b`. The answers must follow the order of `a`.

### Cost

Sorting `b` takes O(m log m) time. Each of the `n` searches takes O(log m), which is at most 17 looks for 100,000 values. The total is O((n + m) log m) time. The sorted copy takes O(m) space.
