## Check every split

You can't tell whether a value belongs in S1 by looking at it alone. It depends on where all the others go. So the simplest way is to try every choice of S1.

For each choice, add up both groups and subtract. If the sum of S1 minus the sum of S2 is `diff`, count it.

The picture below runs the fourth example, `arr = [2, 1, 2]` with `diff = 1`. Each step fills one row.

<figure data-figure="splits"></figure>

This is correct, because every choice of S1 has its own row. But every extra value doubles the rows. With `n` values there are 2^n choices, and each takes O(n) work to add up. That is O(n · 2^n) time, and O(n) space for the two groups. At 200 values it never finishes.

Look at the green rows again, though. S1 has the same sum in both.

## Count subsets of the right sum

That was no accident. The two sums share the total, and S1 must be ahead by exactly `diff`. Lend `diff` to S2 and the groups become equal. So the total plus `diff` is the sum of S1 twice, which gives:

`sum of S1 = (total + diff) / 2`

Watch the boxes in the picture. The second row is the total with the loan added, and it splits into two equal halves.

<figure data-figure="twice"></figure>

The difference is gone. We now count the ways to choose values that add up to one known target, a problem called counting subset sums.

### When no split works

If the total plus `diff` is odd, it has no whole half, so the answer is 0. The next picture runs the second example, `arr = [1, 2]` with `diff = 0`, on a version that forgets this check.

<figure data-figure="odd"></figure>

The other dead end is a `diff` larger than the total. Even with every value in S1, the difference is only the total.

### One box for each sum

Keep a box for each sum from 0 up to the target. Box `s` holds how many ways the values seen so far make `s`. A new `value` gives two kinds of way:

- It goes to S2, so the earlier values make `s`.
- It goes to S1, so the earlier values make `s - value`.

Add the two counts and the box is up to date. Building each count from smaller ones already worked out is called dynamic programming.

In the picture, the blue box is `s - value`, and its count is added to the purple box.

<figure data-figure="boxes"></figure>

### Why right to left

A box must read counts from before the current value came in. Going down from the target, box `s - value` is further left, so this value hasn't changed it yet. Going up, it would already include the value, which could then be used twice. On this example, going up returns 3 instead of 2.

### Zeros count twice

A zero can sit in S1 or in S2, and those are different choices of positions. For a zero, box `s - value` is box `s` itself, so every count doubles. The picture runs the third example, `arr = [0, 0]`.

<figure data-figure="zeros"></figure>

### Cost

Each value visits at most target + 1 boxes, and the target is never more than the total. That is O(n · total) time and O(total) space. With 200 values of at most 50, the total is at most 10,000, so there are about 2 million small steps. The count can pass 64 bits, so take the modulo at every addition.
