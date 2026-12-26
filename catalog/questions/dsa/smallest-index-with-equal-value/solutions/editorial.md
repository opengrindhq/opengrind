## One check per index

Several indexes can match, and we need the smallest. The values are in no promised order, so nothing tells us in advance where a match is.

The direct way is to check every index, write down each match, and return the smallest one. That always reads all `n` values, even when the first one already matches.

We can stop sooner. **Check the indexes from 0 upward, and the first match we meet is the smallest.** Every later index is larger, so there is nothing left to look for.

Each check is one comparison: the value against the remainder of its index. In code the remainder is `i % 10`. The picture below takes the third example. Watch what each miss rules out.

<figure data-figure="first-match"></figure>

### When the list is longer than ten

The remainder of an index below 10 is the index itself. From index 10 on, the remainders start over: 10 gives 0, 11 gives 1, and so on.

It is tempting to stop after one round of remainders. But a match needs two equal numbers, and only the remainder repeats. The value at index 10 is a new one. The picture below runs this idea on a list whose only match is there.

<figure data-figure="past-nine"></figure>

So we check every index up to the end of the list. The answer here is 10, the index, and not its remainder 0.

A miss also never proves that the answer is -1. Only the end of the list does, so `return -1` goes after the loop. The first example is `[7]`. Its only value is not 0, so the loop ends and we return -1.

### Why it's correct

When we return an index, it matches, and every smaller index was checked and missed. So it is the smallest match. When we return -1, every index was checked and none matched.

Two more near-misses get this wrong:

- Starting at index 1. Index 0 matches when its value is 0. On `[0, 5, 5]` the answer is 0, but this returns -1.
- Saving each match and reading on. The picture below shows what happens to the right answer.

<figure data-figure="keep-last"></figure>

### Cost

Each index takes one remainder and one comparison. In the worst case nothing matches and we read all `n` values, so this is O(n) time. We hold only the current index, its value and its remainder, so it is O(1) extra space.

Stopping early helps when a match comes early. It doesn't change the worst case. No method can do better there, because a value we skip could be the only match.
