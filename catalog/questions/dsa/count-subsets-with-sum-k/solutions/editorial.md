## Check every subset

One value never tells you whether to take it. The 3 in a list may finish one subset and spoil another. So the simplest way is to try every choice.

Each position is either taken or left out. Add up the values of each choice, and count the ones that equal `k`.

The picture below does this for `arr = [2, 1, 2]` with `k = 3`. Each column is one choice of positions.

<figure data-figure="every-choice"></figure>

Two columns work, and both hold a 2 and a 1. They count separately, because the two 2s sit at different positions.

Nothing is missed, but `n` values make 2^n choices, and adding up each one takes up to `n` steps. That is O(n · 2^n) time, and O(n) space for the current choice. With 100 values it would never finish.

## Count for each total

Many choices share the same sum, and we don't need to know them one by one. Say 40 different subsets add up to 7. A new 5 turns all of them into subsets that add up to 12. One number, 40, is enough to know that.

So keep a count for each total from 0 to `k`: how many ways the values so far make it. Now add a value `v`. Every subset that makes a total `s` is one of two kinds:

- It leaves `v` out, so the earlier values make `s`.
- It takes `v`, so the earlier values make `s - v`.

No subset is both. The new count for `s` is therefore the old count for `s` plus the old count for `s - v`.

The picture below runs the first example, `arr = [1, 2, 3, 3]` with `k = 6`. Each step adds one value and writes a new row. Watch the arrows: each one carries a count to the total it makes once the new value is taken.

<figure data-figure="counts"></figure>

The row before any value has a 1 at total 0. It stands for the empty choice. Without it, every count would stay 0.

Building each count from smaller ones already worked out is called dynamic programming. This one is known as counting subset sums.

### One row, from the target down

Each row reads only the row above, so one row is enough if we update it in place. The order matters. The count for `s - v` must still be the old one when we read it.

It sits to the left of `s`. So walk the totals from `k` down to `v`, and it hasn't changed yet. The picture below runs this on `[2, 1, 2]` with `k = 3`, the list from the picture of every choice.

<figure data-figure="down"></figure>

### The wrong direction

Walk the totals upwards, and box `s - v` may already include `v`. Then one position is used twice or more. The picture below shows it on `arr = [1, 2]` with `k = 4`. No subset adds up to 4, but the count ends at 3.

<figure data-figure="up"></figure>

The other near-miss is to remove repeated values first. On `arr = [1, 2, 3, 2]` with `k = 3`, that returns 2 instead of 3, because 1 can pair with either 2.

### Cost

Each value visits at most `k` totals, so the time is O(n · k). At the limits that is 100,000 small steps. The one row of counts takes O(k) space.

A hundred 1s with `k = 50` have more subsets than a 64-bit integer can hold. So take the modulo at every addition, not only at the end.
