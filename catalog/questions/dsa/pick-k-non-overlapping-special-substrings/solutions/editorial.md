## Close each piece from its first letter and pick greedily

Any stretch of the string could be a piece, and picking one can block others. We don't know which pieces are special, or which ones to pick.

The brute force checks every piece. A string of 50,000 letters has over a billion of them. Then we still have to choose among the special ones. We need far fewer pieces to look at.

### Where can a special piece start?

A special piece holds every copy of its first letter. So no copy sits before it, and the piece starts at that letter's first copy. There are 26 letters, so there are at most 26 places to start.

### How far must it reach?

Say it starts at the first `a`. It must reach the last `a`. The letters in between need all their copies inside too. If one has a copy further right, the end moves out to reach it. Keep reading until every letter inside has been checked.

A letter inside may instead have a copy before the start. Moving the end can't fix that, so no special piece starts here.

The picture below does this for the string `abcadce`. Watch the brace. The `c` at 2 stretches the first piece, but no piece can start at that `c`.

<figure data-figure="stretch"></figure>

We moved the end only when we had to. So each piece we keep is the shortest special piece from its start. A longer one from the same start covers the same positions and more, so it can only block more. One piece for each start is enough.

There is one more rule: the whole string is not allowed. If the shortest piece from the start covers the whole string, we throw it away. The picture below shows it on `zz`.

<figure data-figure="whole"></figure>

### Which pieces do we pick?

Now we have at most 26 pieces, and want as many as we can without overlap. Sort them by where they end. Take each piece that starts after the last taken piece ends, and skip the others. This is interval scheduling, a greedy method.

In the picture below, watch the long piece from 0 to 5. Taking it would block both `b` and `d`.

<figure data-figure="pick"></figure>

**Why this gives the most.** Look at the first piece we take. It ends before all the others. Take any best choice and swap its first piece for ours. Ours ends no later, so nothing new overlaps, and the count is the same. The same argument then holds for the rest of the string.

So the count we reach is the largest possible. If it is at least `k`, the answer is `true`, since we can leave out any extra pieces.

### The near miss

It is tempting to use each letter's first copy to its last as the piece, and stop there. The picture below runs that on `abab` with `k = 1`.

<figure data-figure="no-stretch"></figure>

With stretching, `a` grows to the whole string and is thrown away. The piece from `b` is dropped, because an `a` sits before it. No special piece is left, so the answer is `false`.

### Cost

One pass finds the first and last copy of each letter. Then each of at most 26 starts reads the string at most once. That is O(26 n) time, which is O(n). Sorting 26 pieces is tiny beside it. We store the two positions of each letter and at most 26 pieces, so the extra space is O(26), which is constant.
