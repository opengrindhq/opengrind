## Watch for a one after a zero

The string can hold many 1s and many 0s, and most of them don't matter. We need to find the one thing that splits the 1s.

The plain way is to find every segment. Walk the string, write down each segment, then count them. That reads each character once, so it is already quick. But it keeps a list, and it goes on reading after the answer is settled.

We don't need the list. The string starts with `1`, so the first segment is always there. A 0 ends it. **Any 1 that comes after a 0 belongs to a second segment.** So we only need to know whether a 0 has gone by.

Keep that in `seen_zero`, a flag, which is a variable that is only true or false. It starts as false and becomes true at the first 0. For each 1, look at it:

- `seen_zero` is false: this 1 is still in the first segment, so read on.
- `seen_zero` is true: this 1 starts a second segment, so return `false`.

If the string ends first, return `true`.

The picture below runs this on `10111`. Watch the third box, where a 1 meets a `seen_zero` that is already true. The last two boxes are never read.

<figure data-figure="split"></figure>

A 0 alone is not enough to return `false`. The next picture runs the same code on `1000`. All three 0s go by, and no 1 follows them.

<figure data-figure="one-segment"></figure>

### Why it is never wrong

When we return `false`, a 0 lies between the first segment and the 1 we just read. They can't be in the same segment, so there are at least two.

When there are two segments, the second one starts with a 1, and a 0 comes before it. We read from left to right, so `seen_zero` is true by then. We can't pass that 1 without noticing.

### The traps

**Counting the 0s.** It is tempting to say that one 0 can't do much harm. On `1101` a single 0 splits the 1s, and the count still says `true`.

<figure data-figure="count-zeros"></figure>

Counting fails the other way too. `1000` has three 0s and one segment.

**Looking for two 0s together.** On `1010` no two 0s touch, yet the 1s are split.

<figure data-figure="double-zero"></figure>

This also gets `1000` wrong: two 0s touch there, but nothing is split.

**Returning `false` at the first 0.** On `10` the 0 comes last, so the answer is `true`. Wait for a 1.

### Cost

Each character is read at most once, so the time is O(n). We keep one flag, so the space is O(1). Listing the segments takes O(n) time and O(n) space. So we save the list, and the reading after the split.

### A shorter way to write it

A second segment always starts where a 0 is followed directly by a 1. So the answer is `true` exactly when `01` is not in the string. It is the same idea, with a text search doing the reading.
