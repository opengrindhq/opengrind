## Try each count

Every operation changes every number, so it is hard to say which index to choose next. The largest number keeps changing too.

So look at one operation another way. The chosen number loses `x`, and that is `y` plus an extra `x - y`. The picture below counts one operation both ways.

<figure data-figure="one-operation"></figure>

Now nothing depends on the order. After `k` operations, every number has lost `k × y`. We also had `k` picks, and each pick took an extra `x - y` off one number.

That turns the question around. Don't choose picks. Choose `k`, and count the picks it needs. A number with 4 left and picks worth 3 needs 2 of them. So we divide what is left by `x - y` and round up. If the total over all numbers is at most `k`, then `k` operations are enough. Any spare picks can go anywhere, because going below zero is fine.

Try `k = 0`, then 1, then 2, and stop at the first that works. The picture below runs this on the first example. Watch the blue part grow while the coloured runs get fewer.

<figure data-figure="try-counts"></figure>

This is correct, because every smaller count was tried first. But each count reads all `n` numbers. In `flat-top`, 100,000 numbers need 10,000 operations, so that is a billion steps. The time is O(n × answer), and the space is O(1).

## Search the count

Suppose `k` operations are enough. Add one more. Every number loses at least as much as before, so no number needs an extra pick. And we have one more pick to spend. So `k + 1` operations are enough too.

The picture below shows both sides for the first example. The first column at each count is the picks needed, and the blue one is the picks we have.

<figure data-figure="two-sides"></figure>

We want the first count that works, and one check in the middle settles a whole side.

Keep two counts, `lo` and `hi`, with the answer always between them. Start `lo` at 0. Start `hi` at the sum of the numbers. A pick takes at least 1, so that many picks always clear them all. Then check the middle count, `mid`.

- If `mid` works, no larger count can be the smallest. Move `hi` onto `mid`, which may be the answer.
- If `mid` fails, so does every smaller count. Move `lo` to `mid + 1`.

Stop when `lo` and `hi` meet. The picture below runs this on the same numbers. The code stops counting picks as soon as they pass `mid`, because the check has already failed.

<figure data-figure="halve-counts"></figure>

Halving a range of possible answers like this is called binary search on the answer. On numbers this small it makes four checks, the same as trying in order. On `flat-top` it makes about 30, where trying in order makes 10,001.

### Why nothing is missed

A count is crossed out for one of two reasons. It fails, or a smaller count also works. The smallest count that works is neither, so it is never crossed out. `mid` is always below `hi`, so each check shrinks the range until one count is left.

### A trap

Rounding the division down loses the last pick. In `floor-trap`, the only number is 4, with `x = 3` and `y = 1`. At `k = 1` the number loses 1, so 3 is left, and a pick is worth 2. One pick still leaves 1, so 2 picks are needed. Rounding down counts only 1, accepts `k = 1`, and returns 1. The answer is 2.

### Cost

Each check reads up to `n` numbers, and each check halves the range. The sum `S` can reach a billion, which needs about 30 checks. That is O(n log S) time. Only a few numbers are kept, so the space is O(1).

`mid × y` can pass what 32 bits hold. Use a 64-bit integer for it in C++ and Java.
