## Recount the flips over each entry

A flip that fixes one `0` can turn a `1` beside it into a `0`. So it's hard to say which three entries to flip first.

Start at the left end. Only one flip covers entry 0: the one that starts there. If the entry is `0`, we must use that flip. If it is `1`, we must not. Then move right and decide each entry in the same way.

We leave `nums` alone and keep a list of where flips started. Two flips over the same entry cancel out. So an entry has turned over only when an odd number of flips cover it. To read an entry, go through the list and count those flips.

The picture below walks the fourth example. At each step, look down the tinted column and count the blue bars.

<figure data-figure="bars"></figure>

If one of the last two entries reads `0`, no flip can start there, so the answer is `-1`.

This is correct, but every entry asks every earlier flip again. A flip that started three or more places back can't reach us, and we still ask it. That is O(n²) time: on 100,000 random entries, about 2.5 billion checks. The list takes O(n) space.

## Flip at each zero

There is no need to count. Make each flip on a copy of the array when we choose it. Then an entry already holds the right value when we reach it.

First, look at why there is never a choice. The picture below draws every place a flip can start as a bar. Add its groups one at a time, and watch which bar is still open for each entry.

<figure data-figure="one-open"></figure>

When we reach an entry, every flip that starts earlier is decided. Every flip that starts later misses it. That leaves the flip that starts right there, so a `0` forces it and a `1` forbids it.

The rule is short: go from left to right, and at each `0`, flip it and the two entries after it. The picture below runs this on the same example.

<figure data-figure="settle"></figure>

The walk stops at the third entry from the end, the last place where a flip fits. The last two entries never get a decision of their own, so check them at the end. If either is `0`, return `-1`.

The picture below shows that ending, on the third example.

<figure data-figure="stuck"></figure>

### Why it's the fewest

The order of flips doesn't matter, and the same flip twice does nothing. So an answer is a set of starting places. The walk never chooses: each entry decides one place, yes or no. At most one set can work, and the walk finds it. If it ends with a `0` left, no set works.

A method that decides one step at a time and never goes back is called greedy. Here it is safe because every step is forced.

### Two easy mistakes

Don't flip a shorter piece at the end. On `[0, 1, 1, 1, 0]`, flipping only the entries that are left gives 3. The answer is `-1`.

Read the flipped copy, not the original. On `[0, 0, 1, 1, 1]`, the first flip turns entry 2 into a `0`. Code that jumps past the flipped entries returns 1, but the answer is `-1`.

### Cost

Each entry is read once, and each flip changes three entries. That is O(n) time. The copy takes O(n) space. If you may change the input, flip it in place and use O(1).
