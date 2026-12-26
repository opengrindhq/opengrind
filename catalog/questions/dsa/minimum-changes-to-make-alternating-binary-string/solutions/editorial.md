## Count the mismatches with one pattern

A flip fixes one character, but it changes how that character compares with both of its neighbours. So we can't treat each equal pair on its own.

The slow way is to try every set of flips and keep the smallest set that works. Each character is either flipped or left alone, so `n` characters give 2ⁿ sets. Twenty characters already give a million.

Look at the finished string instead. Once its first character is chosen, the second must be the other one, then the first again, and so on. So only two strings of length `n` alternate: `0101…` and `1010…`. Call them the two patterns.

To turn `s` into a pattern, we must flip every position where they differ, and no others. Each such position is a mismatch, and the number of mismatches is the number of flips.

We could count the mismatches with each pattern, in two passes. But one count is enough. The picture below reads `s = "0110"` once. Watch the red cells: how many does each column get?

<figure data-figure="both-patterns"></figure>

Always exactly one. The two patterns hold opposite characters at every position, so `s` matches one and mismatches the other. **If `s` has `m` mismatches with one pattern, it has `n - m` with the other.** The answer is the lower of these two counts.

The time still grows the same way as with two passes. We only save the second count.

### Why nothing is missed

The finished string has to be one of the two patterns, and we have the exact cost of both. No mix can do better. A string that follows one pattern and then switches to the other has two equal neighbours where it switches.

### The traps

**Checking one pattern only.** The code below returns the count for the pattern that starts with 0. On `"111"` that is 2, but `101` is one flip away.

<figure data-figure="starts-with-zero-only"></figure>

The shortest test that catches this is `"1"`. It already alternates, so the answer is 0, and this code returns 1.

**Counting equal neighbours.** `"11111"` has four pairs of equal neighbours, so four flips looks right. But a flip inside a run breaks two pairs at once.

<figure data-figure="one-flip-two-pairs"></figure>

This count can also be too low. `"1001"` has one equal pair, but needs 2 flips. Flip either 0, and that character is now equal to its other neighbour.

### Cost

The loop reads each character once and does constant work on it, so the time is O(n). Only the count and the position are kept, so the space is O(1). The patterns are never built: the character at position `i` depends only on whether `i` is even.
