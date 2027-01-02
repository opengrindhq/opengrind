## Climb to the root and count flips

A flag depends on the parent's flag, which depends on the grandparent's, and so on. To know one member deep in the family, it seems we need everyone above it.

### Fill in every generation

The direct way starts at the root and writes out one generation at a time. Then we read position `k` of generation `n`.

Look at the two rules side by side. A true parent has true, then false. A false parent has false, then true. In both, the first child has **the same flag as its parent**. The second child is a **flip**: it has the opposite flag.

The picture below fills in the second example, `n = 4` and `k = 6`.

<figure data-figure="all-generations"></figure>

This is correct, but every generation is twice as long as the one above. Generation 50 has 2^49 members, over 500 trillion. That is O(2^n) time and O(2^n) space, and we want one flag.

### Climb instead

Each member has one parent. So only one line of members, from the asked one up to the root, decides the answer. **Climb that line and count the flips.** An even number of flips cancels out, so the answer is the root's flag, true. An odd number leaves false.

To climb, we need two facts about a member. Counting from zero makes both easy. Call `k - 1` the index. The children of index `q` are at indexes `2q` and `2q + 1`. So:

- **Which child is it?** An even index is a first child, and an odd index is a second child, a flip.
- **Where is its parent?** At half the index, rounded down.

The picture below climbs from the same member. Watch the card: it says how the answer compares with the flag where we stand.

<figure data-figure="climb"></figure>

In binary, the last digit of the index says odd or even, and halving removes that digit. A binary digit is also called a bit, so `flips` ends as the number of 1 bits in `k - 1`. The Python code counts them in one call. The other three languages climb in a loop.

### Why it's correct

After each step, an even `flips` means the answer has the same flag as the member we stand on. An odd `flips` means the opposite. Leaving a first child changes nothing, and leaving a second child switches the two.

The loop stops at index 0, which may be below the root. That is safe. Index 0 is a first child all the way up, so its flag is always true. This is also why `n` is never used: it only says how long the generation is.

### The traps

It is tempting to answer from the position alone: odd is true, even is false. That holds for the children of a true parent only. The picture below tries it with `n = 3` and `k = 3`.

<figure data-figure="odd-position"></figure>

Another slip is using `k` in place of `k - 1`. The first example hides it. The third example, `k = 1`, shows it: the answer comes out false for the root itself.

In JavaScript, `>>` keeps only 32 bits, and an index here can need 49. Halve with `Math.floor` instead.

### Cost

Each step halves the index, so there are O(log k) steps, 49 at most. We keep two numbers, so the space is O(1).
