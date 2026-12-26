## Reverse a block, step over a block

Reversing a few nodes is easy. The hard part is the edges: each reversed block must be joined to the list on both sides, and the blocks change jobs as we go.

### Start with an array

An array has no links to join. Copy the values into one, reverse the first `k`, leave the next `k` alone, and repeat. Then build a new list from the array.

This is correct, and it takes O(n) time for `n` nodes. It also takes O(n) extra space, for the array and the new nodes. But the nodes we need are already in the list. Only some of their links are wrong.

### Change the links instead

A block has to remember one node from before it: the last node of the finished part. Call it `tail`. If we keep `tail` there, we can always join the next reversed block to it. So one walk is enough, and nothing has to be copied.

The first block has no node before it, so we put a placeholder in front of the head. It is called `dummy` in the code.

Then repeat two jobs until no node is left:

1. **Reverse.** Turn up to `k` nodes, so each links back to `prev`, the one turned just before it. Then join the block. `tail` links to its new first node, and its old first node links to the rest. Then move `tail` onto that old first node, which now ends the finished part.
2. **Step over.** Move `tail` along up to `k` nodes, and change nothing.

The picture below runs `[1, 2, 3, 4, 5, 6, 7, 8]` with `k = 3`. Watch the lower row. It loses nodes while a block is being turned, and gets them all back when the block is joined.

<figure data-figure="relink"></figure>

### Why it is correct

At the start of each round, everything up to `tail` is finished, and everything after it is untouched. A round reverses one block, joins it on both sides, and steps over the next. So both facts still hold for the next round.

`node` always moves on before we need it again, so the rest of the list is never lost. At the end, return the node after the placeholder. `head` still names the old first node, which has moved unless the first block is a single node.

### When the list runs out

Both inner loops stop at `k` nodes or at the end of the list, whichever comes first. That settles every short block:

- A short block to reverse is still reversed, like 7, 8 in the picture.
- A short block to leave alone stays as it is.
- If `k` is larger than the list, the whole list is the first block, so all of it is reversed.

### Two near misses

The first forgets to step over. It fails the test `alternation-trap`, shown here.

<figure data-figure="every-block"></figure>

The second counts `k` nodes ahead and reverses only full blocks. That is the rule of a similar question, but not of this one. It fails `partial-tail-trap`.

<figure data-figure="short-left-alone"></figure>

### Cost

Each node is either turned once or stepped over once, so the time is O(n). That is no faster than the array. What we save is memory: a few markers and a counter are all we keep, so the extra space is O(1).
