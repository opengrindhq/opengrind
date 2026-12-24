## Count values in a map

A value can appear in several places in the tree, and nothing marks which value appears most.

The simplest way is to visit every node and keep one count for each different value. A map does this: its key is the value, and what it stores is how many times we have seen it. When every node is visited, find the largest count, then return every value that has it.

The picture below runs this on the fourth example. Watch the two 4s and the two 7s: each second visit finds an entry already there.

<figure data-figure="count-all"></figure>

It is correct, because every node adds exactly 1 to its own value's count. It never uses the tree's order, so it works on any tree.

Each node is visited once, so the time is O(n). When all the values differ, the map holds an entry for every node, so the space is O(n). To do better, we need to know when a count is final, so we can stop storing it.

## Walk in order and count runs

A search tree can tell us that. At each node, read its left side first, then the node, then its right side. This is called an in-order walk, and in a search tree it gives the values sorted, smallest first.

In a sorted list, equal values are neighbours. So all the copies of a value come out in one run, wherever they sit in the tree. Once the value changes, the old value can't come back, and its count is final.

So we only count the current run. `best` is the longest run so far, and `modes` holds every value whose run reached it. After each node, compare `count` with `best`:

- **Longer:** no value in `modes` has come up that many times. Clear the list, keep only this value, and raise `best`.
- **Equal:** this value ties. Add it, and keep the others.
- **Shorter:** change nothing.

The picture below runs this on the fourth example. The two 4s are on different levels of the tree, but they come out side by side. Watch `modes` when the second one is read.

<figure data-figure="count-runs"></figure>

The walk uses a stack, `pending`, a pile where the last node put on comes off first. It holds the nodes whose left side we are still reading.

### Where it goes wrong

The run must go back to 1 when the value changes. Without that, on `stale-run-count` the 7 and the 8 inherit the count of 2 from the 6s. The code returns 6, 7 and 8, and the answer is only 6.

The list must be cleared when a run beats `best`, and only then. Without clearing, `bushy-typical` returns 2, 4 and 4 in place of 4. Clearing on a tie as well loses the 3 on `tie-two-ways`.

### Cost

Each node goes on `pending` once and comes off once, so the time is O(n).

`pending` holds at most one node for each level, so it takes O(h) space, where h is the height of the tree. On a chain of left children, h is n. The rest is three numbers, a flag and the list we return.

That list can be longer for a while than the final answer. Suppose only the largest value repeats: the list fills with every other value first, then is cleared. To avoid that, walk twice: find `best` first, then collect the values whose run reaches it.
