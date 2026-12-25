## Sort a copy and compare

A player can't be judged alone. Whether 20 belongs at place 1 depends on how many players are shorter than 20 and how many are exactly 20, anywhere in the row.

So build the correct row first. It is the same heights sorted from smallest to largest. Sort a **copy**, because we still need the row as it stands. Then go through both rows together and count the places where they differ.

The picture below runs this on the third example. Watch each place turn green when the two heights match, and red when they don't.

<figure data-figure="compare"></figure>

### Why it's correct

The sorted copy says what every place should hold, so comparing place by place is the question itself. Repeated heights need no special care. Three players of height 10 fill the first three places, and it doesn't matter which one stands where.

### The trap: counting drops

It is tempting to skip the correct row and count how often a player is taller than the next one. The picture below runs that on `heights = [2, 3, 1]`.

<figure data-figure="drops"></figure>

There is one drop, but all three places are wrong. A drop only compares two neighbours. It can't see that the shortest player should be at the front.

### Cost

Sorting takes O(n log n) time, and the comparison takes O(n). The copy takes O(n) space. For 100 players this is fast enough, and it works for heights of any size.

## Tally the heights, then walk the tally

Sorting compares heights with each other. Here we don't need to, because a height can only be a whole number from 1 to 100.

Keep a tally: one counter for each possible height. Read the row once, and add one to the counter of each height you meet.

<figure data-figure="tally"></figure>

The tally is enough to know the correct row. The shortest height fills the first places, as many as it was counted. The next height fills the places after that, and so on.

So walk the heights from 1 to 100 and keep `place`, the next place to fill. For each player counted at that height, compare `heights[place]` with the height, then move `place` on by one. The correct row is never stored. In the picture below, watch it fill in under the row now.

<figure data-figure="walk"></figure>

Sorting by counting values instead of comparing them is called **counting sort**.

### Why it's correct

When the walk reaches a height, every shorter player already has a place. So the next free places belong to this height, exactly as many as its counter says. All the counters add up to `n`, so each place is compared once.

### The traps

**Giving each height one place.** A height counted three times fills three places. Moving on after one shifts every later comparison. On `heights = [4, 4, 2, 2, 4, 1]` that mistake returns 3, but the answer is 4.

**Leaving out height 100.** The tally needs 101 counters, so that 100 is a valid index, and the walk must include 100. On `heights = [100, 1]`, a walk that ends at 99 never checks place 1. It returns 1, but the answer is 2.

### Cost

One pass fills the tally, and the walk visits 100 heights and `n` places. That is O(n + 100) time, which is O(n). The tally always has 101 counters, so the extra space is O(1).

This works because the range is small. With heights up to a billion, the tally would be far larger than the row, and sorting a copy is the better choice.
