## Follow the tree

The question is about a tree, but we are given a list. So the first thing to work out is which entry is whose child.

The root is the first entry. After that, each node's children are the next two entries that no node has used. This only works if we take the nodes in list order, top level first. So keep the nodes that wait in a **queue**, a line where we add at the back and take from the front.

Start the queue with the position of the root. Then repeat:

1. Take the front position and compare its value with `x`. If they are equal, return `true`.
2. Otherwise, the next two unused entries are its children. Add the ones that are nodes, and skip any `-1`, a **gap** where no node is.

If the queue runs empty, every node has been compared, so return `false`.

The picture below runs this on the first example. Watch the order in which the entries of the list turn blue.

<figure data-figure="follow"></figure>

This walk is called breadth-first search, or level-order traversal. It never adds a gap, so it is right even when `x` is `-1`.

One shortcut breaks it. In some lists, the children of position `i` always sit at `2i + 1` and `2i + 2`. Here a gap has no child entries, so later nodes move forward. On `[1, 2, -1, 3, -1, 4, -1]` that formula never reaches the 4.

Each node joins the queue once, so the time is O(n) for a list of `n` entries. The queue can hold a whole level at once, up to about half the nodes. So the space is O(n).

## Scan the values

Look again at the order in which the walk took the nodes: positions 0, 1, 2, then 4. That is the list from left to right, with the gap left out. The queue did all that work to give back an order we already had.

The question asks only whether some node holds `x`. It doesn't ask where the node is, or who its parent is. Every node is one entry in the list, so we can compare the entries with `x` and forget the tree.

The picture below scans the first example. Each entry that doesn't match is crossed out, in the list and in the tree.

<figure data-figure="scan"></figure>

### When nothing matches

One match is enough to return `true`. Returning `false` takes the whole list, because any unread entry could still be the match. The next picture shows this on the second example.

<figure data-figure="no-match"></figure>

### The gap that looks like a match

There is one trap: `x` can be `-1`. Then a plain scan finds a `-1` in the list and says `true`, but that entry is a gap. The picture below runs that version on `[6, -1, 8]`.

<figure data-figure="gap-match"></figure>

No node ever holds `-1`. So if `x` is `-1`, return `false` before the scan starts. For any other `x`, a gap can't match, so the loop needs no check for gaps.

### Why it's correct

If the scan returns `true`, some entry equals `x`. That entry isn't a gap, because `x` isn't `-1`, so it is a node. If it returns `false` at the end, every entry was compared, and that includes every node.

### Cost

The scan makes at most one comparison for each entry, so the time is O(n). It can't be faster in the worst case, because an entry we skip might be the only match. It stores nothing but the current entry, so the space is O(1).
