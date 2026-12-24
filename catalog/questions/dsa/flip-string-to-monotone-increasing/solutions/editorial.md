## Try every edge position

Any 1 that stands before a 0 is a problem, and either of the two can be flipped to fix it. Each flip changes what the other characters need, so it is hard to pick flips one at a time.

Think about the finished string instead. It is a block of 0s, then a block of 1s, and either block may be empty. Only one thing can vary: where the edge between them sits. A string of length `n` has `n + 1` such places, counting both ends.

Once the edge is fixed, so is the cost. Every 1 before the edge must flip to 0, and every 0 after it must flip to 1. Add the two counts, and keep the smallest total over all edges.

The picture below does this for `0100110`. Each row is one finished string, and a red cell is a character of `s` that had to flip.

<figure data-figure="every-edge"></figure>

The best row starts with four 0s and costs 2. Notice that the rows for all 1s and all 0s cost 4 and 3. Checking only those two would miss the answer.

This is correct, because every possible finished string has a row. But each row counts all `n` characters again. That is O(n²) time and O(1) space. For 100,000 characters it is about 10 billion reads.

## One pass with a running cost

Suppose we already know the fewest flips that put the first part of the string in order. What does one more character change?

A new 1 changes nothing. The part before it can finish as 0s then 1s, and a 1 at the end still fits.

A new 0 has two choices, shown below for the last 0 of `0100110`.

<figure data-figure="two-choices"></figure>

- **Flip it.** It becomes a 1 at the end, which always fits. The cost is one flip more than before.
- **Keep it.** Then no 1 may stand before it, so every earlier 1 must flip. The cost is the number of 1s so far.

The new fewest is the smaller of the two. So we need only two numbers: the 1s so far and the fewest flips so far.

The picture below runs this on the whole string. Watch the two arrows at each 0: they show which number each choice reads.

<figure data-figure="one-pass"></figure>

The two kinds of 0 both appear. At position 3, keeping the 0 is cheaper, because one flipped 1 pays for the 0s at positions 2 and 3. At position 6 there are three earlier 1s, so flipping the 0 wins. The answer is 2, as before, but each character was read once.

Working out the best answer for each longer part from the one before it is called dynamic programming. Here each answer needs only the previous one, so two variables are enough.

### Why nothing is missed

In the finished string, the last character is either a 1 or a 0. If it is a 1, the part before it can be put in order in the cheapest way, whatever that is. If it is a 0, everything before it must be 0 too, and that has one fixed cost. There is no third case.

Leaving out the second choice is the usual mistake. It flips every 0 that comes after a 1. On `1000` that gives 3, but flipping the single 1 gives 1.

### Cost

Each character takes constant work, so this is O(n) time. Two numbers are stored whatever the length, so it is O(1) space.
