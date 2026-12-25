## Add up both totals for every x

Every `x` splits the numbers into two totals that share `x`. You don't know which `x` makes them equal, or whether any does.

So try them all. For each `x`, add 1 through `x` to get the left total. Add `x` through `n` to get the right total. If they are equal, return `x`. If no `x` works, return -1.

The picture below does this for the third example, `n = 7`. Watch how little changes from one row to the next.

<figure data-figure="every-x"></figure>

This is correct, because it is the question's own rule. But each of the `n` rows adds up about `n` numbers. That is O(n²) time and O(1) space, or about a million additions at the limit.

## Walk x with running totals

When `x` moves up by one, the left total gains one number. So keep it, and add `x` to it.

The right total needs no adding up either. Work out the grand total, 1 through `n`, once. Take the left total away, and only the numbers after `x` remain. The right total includes `x`, so put `x` back.

The picture below tests `n = 7` again, with no adding up from nothing.

<figure data-figure="running-totals"></figure>

Every `x` is still tested until one matches, so nothing is missed. Each test is now one addition and one subtraction. That is O(n) time and O(1) space.

**Trap: stopping when the left total passes the right.** The totals move in jumps, so they can pass without ever being equal. The picture below runs that mistake on `n = 5`, the test `overshoot-trap`.

<figure data-figure="crossing"></figure>

**Trap: leaving `x` out of the right total.** With `n = 3`, that gives 1 + 2 = 3, so the code returns 2. The right total is really 2 + 3 = 5, and there is no pivot. The test `three` catches this.

## Compare with the grand total once

At a pivot, the left and right totals are the same size. No example has a pivot small enough to draw, so the picture below uses `n = 8`, whose pivot is 6.

<figure data-figure="pivot-square"></figure>

So at a pivot, `x × x` is the grand total. The grand total depends only on `n`: it is `n × (n + 1) / 2`. So there is just one number to try: its square root.

### Why it is never wrong

The staircase works for every `x`: twice the left total is always `x × x + x`. Left plus right is always the grand total plus `x`. So left equals right exactly when `x × x` equals the grand total.

That gives both directions. A pivot always passes the check, and a number that passes is always a pivot. It also shows why there is at most one.

### When there is no pivot

Most grand totals are not the square of a whole number. The picture below checks `n = 7`.

<figure data-figure="root-check"></figure>

For the first example, `n = 49`, the grand total is 1,225. Its root is 35, and 35 × 35 is 1,225, so the answer is 35. For `n = 1`, the grand total is 1, so the pivot is 1.

**Trap: returning the root without checking it.** For `n = 10`, the grand total is 55 and the root rounds down to 7. But 7 × 7 is 49, so the answer is -1.

The code works out the root with floating-point numbers, which can be slightly off when they are large. Two short loops move it to the right whole number. For `n` up to 1,000 they never have to.

### Cost

The formula, one root and one check take the same few steps for any `n`: O(1) time and O(1) space.
