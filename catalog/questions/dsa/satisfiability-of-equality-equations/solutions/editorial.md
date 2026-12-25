## Relabel letters until nothing changes

An `==` can force two letters to match without ever naming them together. With `a==b` and `b==c`, `a` must equal `c`, yet no equation says so.

So first find which letters are tied, directly or through others. Give each letter a label of its own. For each `==`, if its letters have different labels, pick one label. Then rewrite every letter that has the other. Letters tied earlier share a label, so they move together.

Once no `==` changes a label, two letters share a label exactly when they must share a number. Then an `!=` breaks only if its two letters have the same label.

The picture below runs this on the fourth example. Watch `d` when `b==c` is read: it changes too, though the equation never names it.

<figure data-figure="relabel"></figure>

Each relabelling leaves one label fewer, so there are at most 25 of them, each over 26 letters. One pass over the list does them all, and a second pass finds nothing to change. That is O(n + 26²) time, which is O(n), and O(26) space.

For 26 letters this is fast. But one `==` may rewrite a whole group. With `k` names in place of 26 letters, the relabelling alone could take O(k²).

## Join letters with a parent array

We don't need to rewrite a whole group. **Every letter can follow links to one letter that stands for the group, so joining two groups changes only one link.**

Each letter points at a parent, and at first it is its own parent. Follow parents until a letter is its own parent. That letter is the root, and it names the group. This structure is called union-find.

For each `==`, find both roots and point one at the other. The `!=` equations wait. Watch the arrows when `b==c` arrives: only `b` gets a new one, but `a` now leads to `d` as well.

<figure data-figure="join"></figure>

Now the groups are final. Go back to each `!=` and compare the two roots.

<figure data-figure="check"></figure>

### Why it is right

Letters in one group are linked by a chain of `==`, so they must share a number. If an `!=` has both its letters in one group, nothing can satisfy it.

If no `!=` does, give each group a number of its own. Every `==` holds, because its letters are in one group. Every `!=` holds, because its letters are in two. So the answer is `true`.

### Why the `!=` equations wait

It is tempting to check each `!=` as you read it. But a later `==` can still tie its letters, as this run shows.

<figure data-figure="too-early"></figure>

The smallest case is `order-trap`: `a!=b`, then `a==b`. The same letter twice needs no special code. In `a!=a` both roots are the same, so the answer is `false`.

### Cost

Each equation takes two walks to a root, and a walk passes at most 25 links. So the time is O(n), and the parents take O(26) space.

On the way up, the code points letters at their grandparents, so later walks are shorter. This is called path halving. With `k` names in place of 26 letters, it keeps the total at O((n + k) log k).
