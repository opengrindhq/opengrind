## Search for the smallest unmarked value each round

The rule is easy to follow by hand. The hard part is finding the next pick quickly, because every pick changes what is still allowed.

Start by doing exactly what the rule says. In each round, look at every position and keep the smallest unmarked value. On a tie, keep the one furthest left. Add it to the score, mark it and its neighbours, and start the next round.

The picture below does this on example 2. Watch the grid fill, one look at a time: the second round looks at everything again.

<figure data-figure="every-round"></figure>

The answer is right, because this is the rule itself. But one pick marks at most three positions, so `n` positions need at least `n / 3` rounds. Each round looks at all `n`. That is O(n²) time. For 100,000 values it is billions of looks. The marks take O(n) space.

## One walk that skips marked positions

A round forgets everything the last round learned about which values are small. Yet the values never change, and a mark never comes off. So we can line up the positions once, from smallest value to largest, and walk along that line.

At each position there are two cases:

- It is marked. The rule can never pick it, so skip it.
- It is unmarked. Pick it, add its value to the score, and mark it and its neighbours.

The picture below runs this on example 2. Watch what lies behind the arrow in the lower row: it is never white.

<figure data-figure="one-walk"></figure>

### Why it's correct

Every position behind the arrow is marked. It was marked when the arrow reached it, or it was picked there and marked itself.

So when the arrow reaches an unmarked position, everything still unmarked is there or further along. No value further along is smaller. This position holds the smallest unmarked value, exactly the one the rule picks next.

Lining up all the values first and then following that line is a use of **sorting**. Copying the rule step by step, as both approaches do, is called **simulation**.

### The traps

**Ties.** When two values are equal, the rule picks the left one. So the earlier position must stand first in line. The picture below shows it on `[2, 2, 9]`. It also shows a skip that comes before a pick.

<figure data-figure="tie"></figure>

Put the later position first, and the score comes out as 2, not 11.

<figure data-figure="wrong-tie"></figure>

**The left neighbour.** The walk moves through values, not through the array. So the position on the left of a pick may still be waiting further along the line. The next picture forgets to mark it, on `[7, 1]`.

<figure data-figure="no-left"></figure>

**The ends of the array.** The first position has no left neighbour, and the last has no right one. Check before you mark.

**A large score.** Up to 50,000 picks of 1,000,000 each add up to 50 billion. In C++ and Java that needs a 64-bit integer.

### Cost

Sorting the positions takes O(n log n) time. The walk visits each position once and marks at most three positions for each pick, so it is O(n). The total is O(n log n) time. The line of positions and the marks take O(n) space.
