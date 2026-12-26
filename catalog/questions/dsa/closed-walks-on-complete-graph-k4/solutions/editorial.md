## Try every walk

Listing the walks of a few steps by hand is easy. The trouble is that each step triples how many there are.

The simplest way is to try them all. From the vertex we stand at, take each of the three steps. When no steps are left, count the walk if it stands at O.

The picture below does this for `n = 4`. Watch the orange boxes: they all get the same number.

<figure data-figure="every-walk"></figure>

It is correct, because every walk is tried once. But there are 3ⁿ of them: 81 for 4 steps, and over 3 billion for 20. So the time is O(3ⁿ). Only the walk being tried is held in memory, which is O(n) space.

## Carry the counts from step to step

The orange boxes hint at the way out. What a walk can do next depends only on where it stands, not on how it got there. So we can throw the walks away and count how many stand at each vertex.

That is four counts, but two are enough. X, Y and Z are joined to the others in the same way. Swap two of their names and the graph is unchanged, so their counts are always equal. Keep `at_o`, the walks at O, and `at_other`, the walks at any one of X, Y and Z.

The picture below adds a step to the walks of two steps. Watch which rows can reach O, and which can reach X.

<figure data-figure="one-more-step"></figure>

So one step changes the counts like this:

- `at_o` becomes 3 times `at_other`.
- `at_other` becomes `at_o` plus 2 times `at_other`.

The next picture runs this for `n = 4`, starting with one walk at O. Watch the two sums at the bottom fill the new row at the top.

<figure data-figure="step-by-step"></figure>

This is dynamic programming: each step's counts come from the counts one step before.

### Why it is correct

Every walk that stands at O now stood at exactly one of X, Y and Z before its last step. The walks at X came from O, Y or Z in the same way. So each sum takes in every walk and counts none twice.

The counts grow fast, so keep only the remainder modulo 1000000007 after each step. The remainder of a sum depends only on the remainders of its parts, so the final one is right.

Two slips break it:

- **Changing `at_o` too early.** The new `at_other` needs the old `at_o`. Change `at_o` first and every count becomes 0, so even `n = 4` fails. Work out both sums, then replace the counts.
- **Counting in 32 bits.** At 22 steps the count at O passes 4 billion, more than 32 bits can hold. The value wraps round, and its remainder is wrong. Use a 64-bit type in C++ and Java, and take the remainder at every step.

### A formula that nearly works

There are 3ⁿ walks and four vertices. Is the answer 3ⁿ / 4, rounded down? The picture below checks it, one step at a time.

<figure data-figure="a-quarter"></figure>

The four counts are never all equal. O is always one ahead of the others, or one behind. The new count at O minus the new count at X is `at_other` minus `at_o`, so the lead changes sides at every step. For 8 steps the formula gives 1640, and the answer is 1641. The exact answer is (3ⁿ + 3) / 4 when `n` is even, and (3ⁿ − 3) / 4 when it is odd.

### Cost

Each step is two short sums, whatever `n` is. So the time is O(n), at most 10,000 passes. Only two counts are kept, so the space is O(1).
