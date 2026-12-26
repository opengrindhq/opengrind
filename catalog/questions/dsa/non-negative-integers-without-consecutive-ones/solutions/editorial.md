## Check each number

One number is easy to judge. The trouble is the range, which can hold a billion of them.

Start with a quick test for one number `x`. Shift `x` one place to the right and lay the copy under it. If `x` has two 1s side by side, one of them now sits right under the other. So `x & (x >> 1)` is 0 exactly when `x` is fine.

The picture below runs this test on every number up to `n` = 6. Watch the bottom row of the test: any 1 there rules the number out.

<figure data-figure="every-number"></figure>

This is correct and takes O(n) time and O(1) space. At `n` = 10⁹ that is a billion tests, which is too slow. We need to count many numbers at once.

## Count while walking the bits of n

Forget `n` for a moment. How many patterns of `k` bits have no two 1s side by side? A pattern may start with 0s here, because a shorter number is just one padded with 0s.

Look at how a pattern of two or more bits starts:

- **With 0.** Any good pattern of `k - 1` bits can follow.
- **With 1.** The next bit must be 0. Then any good pattern of `k - 2` bits can follow.

So `ways[k] = ways[k - 1] + ways[k - 2]`, starting from 1 and 2. These are the Fibonacci numbers. In the picture, each row is the row above with a 0 in front (blue), then the row two above with `10` in front (orange).

<figure data-figure="patterns"></figure>

Now bring `n` back. Compare a number with `n` from the top bit. The first place where they differ decides which is smaller. A number is below `n` when `n` has a 1 there and the number has a 0.

After that 0, the lower bits are free. The 0 also keeps them apart from the 1s above, so they only have to avoid a pair among themselves. With `k` bits left, that is `ways[k]` numbers in one addition.

So walk the bits of `n` from the top. At a 1, add `ways[k]`. At a 0, add nothing, because a 1 there would go above `n`. The picture does this for `n` = 10, which is `1010`. Watch each step settle a whole block.

<figure data-figure="walk"></figure>

If the walk gets through every bit, one number is left: `n` itself. It has no pair of 1s, so add 1. Leaving it out gives 3 for `n` = 4, where the answer is 4.

### When n has a pair of 1s

Suppose `n` shows two 1s in a row. Add `ways[k]` for the second 1 as usual, then stop. Every number that still matches `n` has the same pair, and so does `n`. The picture shows it on `n` = 6, which is `110`.

<figure data-figure="stop"></figure>

Going on would count numbers that are not allowed. For `n` = 3 it gives 4, and the answer is 3.

### Why nothing is missed

Each number below `n` has exactly one first place where it differs. If it has no pair of 1s, it is counted at that place and no other. After a pair in `n`, there are no such numbers left to find.

### The method: digit DP

Counting numbers up to a limit one digit at a time is called digit DP. The usual version carries two facts from bit to bit: whether the number still matches `n`, and what the previous bit was. Here `ways` holds the answers for every number already below `n`, so the walk only follows the numbers that still match.

### Cost

`n` has about log₂ n bits, at most 30. Filling `ways` and walking the bits each take one step per bit. That is O(log n) time, and `ways` takes O(log n) space.
