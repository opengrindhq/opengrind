## Try every triplet

Each triplet is easy to check: XOR its three values, then count the 1s in the result. What's hard is the number of triplets.

Start with that direct check anyway. XOR compares binary digits column by column. It writes a 1 where an odd number of the values have a 1, and a 0 elsewhere.

The picture below runs every triplet of the fourth example. Watch the bottom line of the binary digits: its count of 1s decides the triplet.

<figure data-figure="every-triple"></figure>

This is correct, because no triplet is skipped. But three arrays of 2,000 values make 8 billion triplets. That is O(n·m·p) time for arrays of lengths n, m and p, with O(1) space. We need to settle many triplets at once.

## Count by parity

We don't need the count of 1s itself, only whether it is even or odd. This even-or-odd property is called parity.

Write three values under each other and look at one column. Two 1s in the same column XOR to 0, so they disappear together. Everything else drops into the result. The picture below crosses out each such pair.

<figure data-figure="cancel"></figure>

Taking away pairs never turns an even number odd, or an odd one even. So the XOR has an even count of 1s exactly when the three values' counts add up to an even number. That sum is even when none or two of the three counts are odd.

So a value matters only through its side, set by its count of 1s and not by the value itself. The number 3 is odd, but it has two 1s, so it is on the even side. One pass over each array counts the values on each side.

<figure data-figure="counts"></figure>

Now pick one side from each array. That names a group of triplets, and all of them get the same answer. The size of the group is the three counts multiplied. There are two sides in each of three arrays, so there are only 2 × 2 × 2 = 8 groups.

The picture below goes through them. The grid is the same one the brute force filled a cell at a time.

<figure data-figure="groups"></figure>

### Why nothing is missed

Every value is on exactly one side, so every triplet is in exactly one group. Nothing is skipped or counted twice. Equal values at different indices each add one to their side, so they are counted apart.

The near-miss is to count only the group where all three are even. Two odd counts also add up to an even number. On `a = [1]`, `b = [1]`, `c = [0]`, that mistake returns 0, but the answer is 1.

The answer can reach 8 billion, which doesn't fit in a 32-bit integer. Use a 64-bit one for the total and the products.

### Cost

Each value is read once, and a value has at most 30 binary digits. That is O(n + m + p) time. The eight groups are a fixed amount of work. We store two counts for each array, so the space is O(1).
