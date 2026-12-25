## Sort the distinct values

In a sorted list, the largest value is last. The second largest looks easy too: read the place before it. Repeats are what break this.

Take `arr = [6, 4, 8, 7, 8, 5]`. The picture below sorts it and reads the second place from the end. Then it drops the repeats and reads that place again.

<figure data-figure="each-once"></figure>

With the repeats kept, that place holds 8, a copy of the largest. The answer is 7. So keep each value once, sort what is left, and read the second from the end. If fewer than two distinct values are left, return -1.

This is correct and short. Sorting takes O(n log n) time, and the copy takes O(n) space. But it puts every value in order, and we only read one place. We can do less work.

## One pass, keep two values

Once two larger distinct values have been read, a value can never be the second largest. So we need to remember only two: the largest value so far, and the largest value below it.

Keep them in two slots, `top` and `second`, both empty at first. Read the list once. Each value `x` does one of three things:

- **It beats `top`, or `top` is empty.** The old `top`, if there is one, moves down to `second`. Then `x` takes `top`.
- **It is below `top`, and it beats `second` or finds it empty.** It takes `second`.
- **Anything else.** It equals `top`, or it is no larger than `second`. Skip it.

The picture below runs this on the same list. Watch the orange line, which marks the value in `second`. It only ever rises, and a value below it is out for good.

<figure data-figure="hold-two"></figure>

The line ends at 7, so the answer is 7. When 8 arrived, the old largest, 6, didn't need a search. It was already the best value below 8.

### Why nothing is missed

After each value, `top` is the largest value read so far. `second` is the largest one strictly below it. A new largest keeps this true, because every earlier value is at most the old `top`. A smaller value keeps it true too, because it takes `second` only when it is better. So at the end the two slots are right for the whole list.

### When the second slot stays empty

If every value is the same, nothing is ever below the largest. The picture below shows it on `arr = [4, 4, 4]`.

<figure data-figure="stays-empty"></figure>

### The traps

A copy of the largest must not count as a new largest. On `arr = [8, 8, 8, 5, 2]`, code that tests `x >= top` moves 8 down into `second`. It returns 8, but the answer is 5.

An empty slot also needs a mark that no value can equal. Starting `second` at -1 looks handy, since -1 is what we return when there is no answer. But on `arr = [-3, -9]`, -9 never beats -1. That code returns -1, and the answer is -9. Python can use `None`. The other three languages here keep a flag beside each slot that says whether it is filled.

### Cost

Each value is compared with at most two held values, so its work is constant. That makes O(n) time for the whole list. The two slots take O(1) space, however long the list is.
