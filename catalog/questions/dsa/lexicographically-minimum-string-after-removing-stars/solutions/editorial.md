## Per-letter stacks of positions

Each star must delete the smallest letter to its left. That letter may have several copies, and the choice changes the result.

The simplest way is to walk back from each star, over every letter still there, and find the smallest. That is slow when there are many stars. With 50,000 letters followed by 50,000 stars, the walks read more than a billion letters, which is O(n²). It also leaves the main question open: which copy should go?

### Which copy to delete

Take `bac*bc*`. The first star deletes the `a`. The second star then has `b`, `c`, `b`, `c` on its left, so it must delete a `b`. The picture below tries both.

<figure data-figure="which-copy"></figure>

When we delete the first copy, the letters between the copies slide forward. None of them is smaller than the smallest letter, so the string never gets smaller that way. So each star should delete the copy closest to it.

### Finding it without walking back

A star needs two things: the smallest letter still there, and the closest copy of it. So we keep a stack of positions for each letter. A stack is a pile where we only add or remove at the top. We read from left to right, so the newest position is always on top, and that is the closest copy.

A letter puts its position on its own stack. A star looks through the stacks from `a` to `z`, stops at the first one that isn't empty, and takes its top. The picture below runs this on the same string. Watch pile `b` when the last star arrives.

<figure data-figure="piles"></figure>

A deleted position has left its stack, so no later star can take it again. At the end, the letters never deleted are the answer, in their original order.

### Why later stars can't spoil it

Suppose a star deletes the closest `b`, and we compare that with deleting an earlier one. Both ways leave the same letters, only in different places. So every later star deletes the same letter both ways.

If a later star deletes the other `b` too, the two results are equal. If not, that `b` stands further forward in ours, before letters that are no smaller. So ours is never the bigger string.

Deleting the earliest copy breaks this. On `aba*` it leaves `ba`, but the answer is `ab`.

### Cost

A letter takes one step. A star looks at up to 26 stacks and removes one position. That is at most 26 × n steps, so O(n) time for a fixed alphabet. Each position is on a stack at most once, so the space is O(n).
