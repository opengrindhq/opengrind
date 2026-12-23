## Relink as you go

A value may appear once, twice or a hundred times. We must keep one node for each value and drop the rest, without losing the way to the nodes behind them.

If the list were in any order, a copy could be anywhere. We would have to remember every value seen so far, for example in a set. That is O(n) extra space.

This list is sorted, so equal values stand side by side. A value can't come back once a larger one has appeared. So there is nothing to remember: comparing a node with the one after it finds every copy.

Keep one pointer, `node`, on the last node we decided to keep. It starts on the head. Then look at the node after it:

- **Same value:** it is a copy. Set `node.next` to `node.next.next`, so the list goes straight past it. `node` stays where it is.
- **Different value:** it is the first of a new value. Move `node` onto it.

Stop when nothing comes after `node`. The picture below walks the first example. Watch the three -1s: `node` stays on the first until both copies are gone.

<figure data-figure="walk"></figure>

The first node is always kept, so the list still starts at `head`. Return it. An empty list has no node to start on, so the loop never runs and `head` is returned as it came.

### Why it is correct

Everything up to `node` holds each value once. That is true at the start, when it is only the head. Dropping a copy doesn't change it, and `node` moves only onto a new value. When the walk ends, "up to `node`" is the whole list.

No value is lost either. A node is dropped only when `node`, which stays, holds the same value.

### The trap: moving on too soon

It is tempting to move `node` forward after every step. But after linking past a copy, the new next node has not been compared yet. It may be one more copy.

The picture below makes that slip on the same list. Watch the third -1 turn red.

<figure data-figure="too-soon"></figure>

It returns `-1, -1, 0, 2`. A pair of equal values hides the mistake, because there is no second copy to miss. Test with three in a row, such as `3, 3, 3, 5`.

### Cost

Each step either drops one node or moves `node` onto one. With `n` nodes, that is at most `n - 1` steps, so the time is O(n). We change links in the list we were given and keep one pointer, so the extra space is O(1).
