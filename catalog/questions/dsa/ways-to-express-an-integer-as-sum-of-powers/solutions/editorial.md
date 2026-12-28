## Try every set of bases

Whether to use a number depends on all the others. A 2 may finish one set and spoil the next. So the simplest way is to try both choices for every number.

Go through 1, 2, 3 and so on. In the code each number is called `base`, and `power` is `base` raised to the power `x`. Take its power, or leave the number out. Then ask the same question about what is left, starting from the next number.

A path ends in one of two ways. If nothing is left, the numbers taken form one set that works. If the next power is too big, no later number fits either.

Step through the picture, which makes 10 with squares (`n = 10`, `x = 2`).

<figure data-figure="choices"></figure>

One path reaches 0. It takes 1 and 9, the squares of 1 and 3.

Each path makes different choices, so every set is counted exactly once. But each number can double the paths. That is O(2^n) time in the worst case, when `x` is 1. With `n = 60` it already takes about 200,000 calls, and `n` goes up to 300. The call stack takes O(n) space.

## Count reachable totals one base at a time

Many sets reach the same total, and we don't need to know them one by one. Take `x = 1`. Both {1, 2} and {3} add up to 3. A new 4 turns both into sets that add up to 7. The number 2 is enough to know that.

So keep one count for each total from 0 to `n`: how many sets of the numbers so far make it. Now add a number whose power is `p`. Every set that makes a total `t` is one of two kinds:

- It leaves the number out, so the earlier numbers make `t`.
- It takes the number, so the earlier numbers make `t - p`.

No set is both. The new count for `t` is the old count for `t` plus the old count for `t - p`.

The picture below runs `n = 6` with `x = 1`, so each number is its own power. Each step adds one number and writes a new row. Watch the blue counts: they land further right, in the purple boxes.

<figure data-figure="counts"></figure>

The first row has a 1 at total 0, for the empty set. Without it, every count would stay 0.

With a larger `x`, only the distances change. For `x = 2` the blue counts move 1, 4, then 9 to the right.

Building each count from smaller ones already worked out is called dynamic programming. When each item is used at most once, like here, it is known as the 0/1 knapsack.

### One row, from the top down

Each row reads only the row above, so one row is enough if we update it in place. But the count for `t - p` must still be the old one when we read it.

It sits to the left of `t`. So walk the totals from `n` down to `p`, and it hasn't changed yet. The picture runs this for `n = 3` and `x = 1`. The blue box is never an orange one.

<figure data-figure="down"></figure>

### The wrong direction

Walk upwards, and the box you read may already include this number. The picture shows the same `n = 3`. It returns 3 instead of 2, because it also counts 1 + 1 + 1.

<figure data-figure="up"></figure>

### Where to stop

Stop at the first power larger than `n`, not at the first one equal to it. For `n = 9` and `x = 2`, the only set is 3 alone, because 3² is exactly 9. Stopping early returns 0.

### Cost

A number is used only if its power fits in `n`. There are about n^(1/x) of those: 300 when `x` is 1, and 17 when `x` is 2. Each visits at most `n` totals, so the time is O(n · n^(1/x)). That is at most 90,000 small steps. The row of counts takes O(n) space.

For `n = 300` and `x = 1` there are over 114 billion sets. That doesn't fit in a 32-bit integer, so take the modulo at every addition.
