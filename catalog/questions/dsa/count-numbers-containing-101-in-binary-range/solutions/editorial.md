## Check every number

Checking one number is easy: write it in binary and look for `101`. The hard part is how many numbers there can be.

Start with the easy way anyway. Go from `low` to `high`, check each number, and count the ones that match. The picture below does this for 4 to 10.

<figure data-figure="each-number"></figure>

It is correct, because every number is looked at. But the range can hold a trillion numbers. Each one costs a step for each of its bits, so this is O((high − low) × log high) time. The text of one number takes O(log high) space.

## Walk the bits of the bound

We need to count many numbers without looking at each one.

First, make the range simpler. Count the matches from 0 to `high`, then take away the matches from 0 to `low - 1`. What is left is the matches from `low` to `high`. So we only need to count from 0 up to a bound `n`.

### What to remember about the bits

Read a number's bits from the left. To spot `101`, we don't need all the bits read so far. We need only how much of `101` they end with. The picture below shows the four situations, and where each new bit leads.

<figure data-figure="endings"></figure>

Look at the move from 10 on a 0. The bits now end in `100`, and no part of `101` starts there. So we fall back to nothing, not to 10.

### Count the free bits in advance

Suppose some bits are fixed and the next `k` are free, each 0 or 1. How many ways to fill them end in found? It depends only on `k` and the situation we are in.

The first free bit is a 0 or a 1. Each choice leads to a situation with one free bit fewer, and that count is already in the row above. So each box adds two boxes. The picture below fills them, working out one box aloud in each row.

<figure data-figure="free-bits"></figure>

### Split the numbers into blocks

Now walk the bits of `n` from the left. Where `n` has a 1, put a 0 there instead. Every number that starts this way is smaller than `n`, so the bits after it are free. That is a whole block, and one box gives its count.

Then keep the real 1 and go on. Where `n` has a 0, there is no choice, because a 1 would go past `n`.

The picture below counts from 6 to 22, so it walks 22 and then 5. Watch the blue block of 16 numbers counted in the first step.

<figure data-figure="blocks"></figure>

Saving answers for each position and situation like this is called digit DP (dynamic programming over the digits).

### Why nothing is missed

Take any number smaller than `n`. At the first bit where they differ, it has a 0 and `n` has a 1. So it sits in exactly one block, the one split off at that bit. That leaves `n` itself, in no block. We check it at the end.

Forgetting `n` itself is the usual mistake. With `low = 5` and `high = 5`, it returns 0, but the answer is 1.

### Cost

A bound of a trillion has 40 bits. There are four boxes for each bit, and each walk takes one step for each bit. So this is O(log high) time. The boxes take O(log high) space.
