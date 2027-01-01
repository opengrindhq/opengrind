## Play the game, always taking from the two largest piles

A turn needs stones in two piles. If we choose badly, one pile is left alone at the end and its stones are wasted.

Take three piles of 5. Suppose we use only `a` and `b` until both are empty. That scores 5, and all of `c` is left. But 7 points are possible.

So we shouldn't let one pile stay large while the others shrink. Each turn, find the two piles with the most stones left. Take one stone from each. Stop when the second of them is empty.

The picture below runs this on the second example. Watch the lines: the longest two always shrink, so the piles stay close in size.

<figure data-figure="turn-by-turn"></figure>

Seven turns use 14 of the 15 stones. Always taking the choice that looks best right now is called a greedy approach.

### Cost

Each turn does a few comparisons and removes two stones. With `a + b + c` stones that is O(a + b + c) time. Three counts and a score take O(1) space. For piles of 100,000 this is up to 150,000 turns, which is fast enough. But we can find the score without playing at all.

## Take the smaller of two limits

Ask what stops us from scoring more. There are two limits.

- **All the stones.** Every turn uses two. So the score is at most half the total, rounded down.
- **The stones outside the biggest pile.** A turn takes at most one stone from the biggest pile. Its other stone comes from the two smaller piles. So the score is at most the sum of those two.

The answer is the smaller limit. The picture below works it out for the fourth example, where `c` has more stones than `a` and `b` together. Watch the grid: each column is one turn.

<figure data-figure="rest-runs-out"></figure>

The two smaller piles run out first, so the last three stones of `c` are never used.

Now take three piles of 5 again. No pile is too big, so half the total is the smaller limit.

<figure data-figure="half-the-stones"></figure>

### Why the smaller limit is always reached

There are two cases.

- **The biggest pile has more than half the total, rounded down.** Then it has a partner for every stone in the other two piles. The score is the sum of those two piles.
- **No pile has more than that half.** Lay the stones out pile by pile, in two lines of that length. The two stones in a column are too far apart to be in the same pile. So every column is a turn, and at most one stone is left over.

### The mistakes to avoid

Halving the total alone forgets the biggest pile. On piles of 1, 1 and 100 it gives 51. Only two stones can be taken from the small piles, so the answer is 2.

Adding the two smaller piles alone forgets that they can be taken together. On three piles of 5 it gives 10, but 15 stones are only enough for 7 turns.

### Cost

Finding the total and the biggest of three numbers takes the same few steps for any input. That is O(1) time and O(1) space.
