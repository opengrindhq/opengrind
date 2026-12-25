## Compare each number with every earlier one

The numbers we keep can sit far apart, with others in between. So we can't tell where the best subsequence starts, or which numbers it skips.

Call a subsequence that follows the rule a chain. Every chain ends at some number. So work out the longest chain that ends at each number, and take the largest.

The number just before `x` in a chain must be `x - difference`. So look at every earlier number, find the ones with that value, and take the longest chain among them. Then add one for `x`. If there is none, `x` is a chain on its own, of length 1.

The picture below does this on `[1, 7, 4, 10, 7, 10]` with difference 3. Watch the grey numbers: each step compares its number with all of them.

<figure data-figure="every-earlier"></figure>

It is correct, because the number before `x` has to be one of the earlier ones, and we try them all. But 100,000 numbers need about 5 billion comparisons. That is O(n²) time, which is too slow, and O(n) space for the lengths.

## Keep the longest chain for each value

Most of those comparisons find nothing. We know the exact value that must come before `x`, so there is no need to search for it.

Keep one length for each value seen so far: the longest chain that ends at it. A new number reads the entry for `x - difference`, adds one, and writes the result under its own value.

The picture below runs this on the same list. Each step reads at most one entry, in green, and writes one, in purple. Watch the entry for 7. The second 7 comes after the 4, so its length goes from 1 to 3.

<figure data-figure="one-lookup"></figure>

The entries live in a hash map, which finds a key in constant time on average. The key is the value, and what it holds is the length. Building each answer from smaller ones already worked out is called dynamic programming.

### Why one length is enough

The next number cares only about the value before it, not its position. So two chains that end at 7 can be extended by exactly the same later numbers. The longer one always does at least as well, so the shorter one can be forgotten.

Order is safe too. We scan from left to right, so every entry comes from an earlier number.

Code that keeps the first length it finds for a value goes wrong here. The 7 stays at 1, the last 10 gets only 2, and the code returns 3 instead of 4.

### When the difference is 0

Now `x - difference` is `x` itself. The entry a step reads is the one it then writes, so the order of the two matters. The picture below runs `[7, 7, 7, 2]` with difference 0.

<figure data-figure="zero-difference"></figure>

If the code first made sure that `x` had an entry of at least 1, and only then read it, the first 7 would find itself. It would return 4 on this list, and the answer is 3.

### Cost

Each number takes two reads and one write, so the scan is O(n) time on average. There is at most one entry for each different value, so the space is O(n).
