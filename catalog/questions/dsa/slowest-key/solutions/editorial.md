## Write down every press and sort

The list holds the moment each key was released, not how long its press lasted. How long a press lasted is the gap between two neighbors in the list.

The first key is pressed at time 0, so its press lasts `release_times[0]`. Every later press starts when the one before it ends. It lasts `release_times[i] - release_times[i - 1]`.

The simplest way is to work out every press and write it down as a pair: how long it lasted, then its key. Sort the pairs from largest to smallest. Pairs are compared by time first. When the times are equal, the letters decide, and the larger letter goes first. So the first pair is the answer.

The picture below does this on the second example, where two presses tie.

<figure data-figure="sort-pairs"></figure>

This is right, but it does more than we need. Sorting puts all the presses in order, and we only want the first. It takes O(n log n) time, and the list of pairs takes O(n) space.

## Keep the best press in one scan

A press that loses once can never be the answer, because the press that beat it is still there. So we don't need the list. One press is enough to remember, the best so far.

Start with the first press as the best. Then read the others in order, and compare each one with the best:

- **Longer.** It becomes the best.
- **Equally long.** It becomes the best only if its letter is larger.
- **Shorter.** Skip it.

The picture below runs this on the first example. Watch the purple stretch. It starts with the press being read and is as long as the best so far, so a press that reaches past it wins.

<figure data-figure="scan"></figure>

The next picture runs it on the second example, where a press ends exactly at the edge of the purple.

<figure data-figure="tie"></figure>

### Why it is correct

After each step, the best is the answer for the presses read so far. That is true at the start, when only the first press has been read. Each later press either replaces the best or loses to it, by the same rule the question uses. When the scan ends, that covers every press.

### Three ways to get it wrong

**Ignoring a tie.** If only a longer press can replace the best, the first of two equal presses always stays. On `tie-breaker-second-larger` this returns `a` instead of `b`.

<figure data-figure="tie-ignored"></figure>

**Adding up the presses of one key.** The question asks about a single press. On `sum-durations-trap` the three presses of `a` add up to 25, but none of them lasted as long as the one press of `b`.

<figure data-figure="totals"></figure>

**Forgetting the first press.** It has no release before it, so it is easy to skip or to count as 0. On `first-key-longest-trap` the first press lasts 100 and the others last 5. A scan that counts it as 0 returns `c` instead of `a`.

### Cost

Each press is read once, with one subtraction and at most three comparisons. That is O(n) time. We can't skip a press, because the one we skip could be the longest. Only the best key and its time are kept, so the extra space is O(1).
