## Walk up from q, then re-hang

Moving a whole subtree sounds like a lot of work. In a parent list it is not: a node's children don't appear in its own entry, they name it from theirs. The hard part is something else. `q` may be inside the very piece we are moving.

### The easy case

Suppose `q` is not below `p`. Then write `q` as the parent of `p`, and stop. Everything under `p` still names the same parents, so it all comes along. If `p` already hangs from `q`, this writes the value that was there, and the list stays the same.

### Where it breaks

Now suppose `q` is below `p`. The picture below shows the fourth example, first as given, then after writing only that one entry.

<figure data-figure="closed-loop"></figure>

The result is not a tree. So before we write anything, we must know which case we are in.

### Is q below p?

We could search down from `p`. But the list only says who is above a node, so going down means building lists of children first.

**Going up needs nothing extra: `q` is below `p` exactly when climbing from `q` meets `p`.** The nodes above `q` form a single path to the root, called its ancestors. If `p` is on that path, `q` is in its subtree. If the climb passes the root, it is not.

The picture below climbs in the first example. The climb never meets node 1, so one entry changes.

<figure data-figure="climb-out"></figure>

In the fourth example, the climb ends the other way. Watch it reach the node we want to move.

<figure data-figure="climb-in"></figure>

### Move q out first

When `q` is below `p`, it takes `p`'s place: its new parent is `p`'s old parent. Now `q` is no longer below `p`, so `p` can hang from it.

If `p` was the root, its old parent is -1. Copying that value makes `q` the new root, so the root needs no case of its own.

<figure data-figure="rehang"></figure>

### Why it is correct

After the first write, `q` hangs where `p` used to, and climbing from it leads to the root without meeting `p`. Putting `p` under `q` then can't close a loop. No other entry changes, so every other node keeps its parent, as the question asks.

### Near misses

**Losing the old parent.** If you change the input list itself and write `p`'s entry first, `p`'s old parent is gone. Node `q` then gets itself as its parent. Our code reads from the old list and writes to a copy. The test `balanced-into-own-child` catches this.

**Checking only one level.** Asking whether `q`'s parent is `p` finds a child of `p`, but not a node further down. In the fourth example `q` is two levels below, and that check misses it.

### Cost

The climb visits each node at most once, and it is longest when the tree is one long chain. Copying the list also takes one step per node. That is O(n) time, and O(n) space for the copy.
