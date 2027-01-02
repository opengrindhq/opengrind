## Read the whole pool for every score

One player's reward limits everyone else's. Give out a value that is too big, and the higher scores may have nothing left.

Players with the same score must get the same value. So work with scores, not players. Count how many players share each score, and how many copies the pool has of each value. A score with two players needs a value with at least two copies.

Which score goes first? The lowest. Nothing has to be smaller than its value, so it can take the smallest value with enough copies. Then move up. Each next score needs a value above the last one given, again with enough copies, and again the smallest.

The simplest way to find that value is to read the whole pool each time. The picture below does this on the fourth example. Each row is a score and each column a value, and each step fills one row.

<figure data-figure="whole-pool"></figure>

This is correct but slow. With `n` players and `m` items, there can be `n` different scores and `m` different values. That is O(n × m) reads, or 10 billion for 100,000 of each. Sorting the scores adds O(n log n). The counts and the answer take O(n + m) space.

## Sweep the scores upward

Most of those reads were a waste, because they went back to values that were already too small. Sort the values, and we can see which ones never need another look.

Put a marker on the smallest value and start with the lowest score. At each value, one of two things happens:

- **Too few copies.** Skip it. This score will get something bigger, and every higher score must get more than that. So no later score can use the skipped value either.
- **Enough copies.** Give it, and step past it. Higher scores need more than this value, so it is finished too, even if copies are left over.

Either way, the marker never goes back. Watch the crosses in the picture below. Each step reads one cell and crosses out the rest of its column.

<figure data-figure="sweep"></figure>

The first approach filled all 24 cells. This one read six. Moving one marker through the scores and another through the values, each only forward, is called two pointers.

### Why it is correct

The lowest score gets the smallest value with enough copies. Nothing smaller could work. The next score then has the lowest possible bar to clear, so its smallest value is the best it could ever get. The same holds all the way up. That is why every score can have its smallest value at the same time.

It also tells us when to give up. If a score runs out of values, a different choice lower down would only have raised the bar. The picture below shows this with scores 1 and 2 and the values 5 and 5.

<figure data-figure="runs-out"></figure>

Leftover copies are the trap here. A second 5 is still in the pool, but score 2 must get more than score 1. Code that lets it take the 5 returns `[5, 5]`. The right answer is an empty list.

### Cost

Counting takes one pass over each list. Sorting the scores takes O(n log n) time, and sorting the values O(m log m). The sweep itself is short: each step moves the marker forward, so it takes at most `m` steps. The total is O(n log n + m log m) time. The counts, the sorted lists and the answer take O(n + m) space.
