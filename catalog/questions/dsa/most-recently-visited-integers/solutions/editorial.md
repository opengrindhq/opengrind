## Walk back from each -1

Each `-1` asks two things: how many `-1`s have come in a row, and which positive integer sits that many places back. Both answers are already in the list, to the left.

So the simplest way is to walk left. First walk to the start of the run of `-1`s. That gives `k`. Then keep walking and count positive integers until you meet the `k`-th one. If the walk reaches the start of the list first, the answer is `-1`.

The picture below does this on the first example. Watch the last three steps: each walk starts from nothing and passes the same values again.

<figure data-figure="walk-back"></figure>

This is correct, but one walk can cover the whole list. With `n` values, that is O(n²) time. Besides the answers, it needs O(1) space.

With at most 100 values, it still runs quickly. But the repeated walks show what is worth remembering.

## A growing list and a run counter

The walk looks for the same two facts every time, so keep them as you read:

- `seen`, a list of every positive integer so far. The newest is at the end.
- `dashes`, the number of `-1`s in a row.

A positive integer goes on the end of `seen` and sets `dashes` back to 0. A `-1` adds one to `dashes`. Its answer is then `dashes` places back from the end of `seen`, at index `len(seen) - dashes`. If that index is below 0, the list is too short and the answer is `-1`.

The picture below runs this on the same example. Watch what a positive integer changes: the count starts again, but the list keeps everything.

<figure data-figure="one-pass"></figure>

The last `-1` reads 7, the very first value. Four other answers came before it, and none of them removed anything from the list.

This list is often called a stack, because new values go on one end and lookups count from that end. But nothing is ever popped here.

### Why it is correct

Every positive integer joins `seen` when it is read, and none is ever removed. So counting back from the end gives the most recent, then the one before it, and so on. And `dashes` goes up on each `-1` and back to 0 on each positive, so it is always the `k` of the current run.

### A count that never starts again

It is easy to forget to set `dashes` back to 0. Then the count covers every `-1` so far, and later lookups go too far back. The picture below runs that mistake on `[5, -1, 6, -1, -1, -1]`.

<figure data-figure="never-reset"></figure>

The opposite mistake is to clear the list as well when a positive arrives. On the same input, the 5 would be gone when the third `-1` needs it.

### Cost

Each value is handled once: one append, or one lookup by index. That is O(n) time. If every value is positive, `seen` holds all of them, so the space is O(n).
