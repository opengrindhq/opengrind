## Copy the values, then rebuild

Turning a block around is a small job. The hard part is the edges: each turned block must join up with the list on both sides, and a short last block must not be touched.

An array has no links to join. So copy the values into an array and turn each full block around by position. Then build a new list from the array, one node per value.

The picture below does this for the list 1 to 5 with `k = 2`. Watch the last value: it has no partner to make a full block, so no step touches it.

<figure data-figure="copy"></figure>

This takes O(n) time. It also takes O(n) space, for the array and the new nodes. The nodes we need are already in the list, so we can relink those instead.

## Reverse each full block in place

Work through the list one block at a time. Two questions decide everything: is this block full, and what does it join to?

**Is it full?** Look `k` nodes ahead before changing any link. If the list ends first, the block is short, and we stop.

**What does it join to?** The node before the block, `group_prev`, must lead to the block's new first node. The first block has no node before it, so put a placeholder node in front of the head. Now every block is handled the same way.

The picture below walks the same list, one block a pass. Watch `group_prev`: after each turn it moves to the block's last node, ready for the next one.

<figure data-figure="blocks"></figure>

### Turning one block

The block is full, and `kth` is its last node. Save the node after it as `group_next`. Then go through the block with two names. `cur` is the node to turn, and `prev` is the node it should point to.

`prev` starts on `group_next`, not on nothing. That one choice joins the block to the rest of the list. The first node turned will be the last one in the block, so it has to lead to `group_next`.

When `cur` reaches `group_next`, the whole block is turned. Then point `group_prev` at `kth`, the new first node.

The picture below follows these links on the same list. Look at the lower row too: it is what you get by following links from the placeholder. Partway through a block, a node is missing from it. It comes back when the block is hooked up.

<figure data-figure="turn-block"></figure>

### Why it is correct

After every pass, the list up to `group_prev` is finished, and everything after it is untouched. A pass turns one full block and joins it on both sides, so this stays true. When fewer than `k` nodes are left, they are already in the right order.

The look ahead must come first. Take the list 1 to 8 with `k = 3`. Turning the last block without checking gives 8, 7 at the end, but it must stay 7, 8.

Return the placeholder's next node. `head` still names the old first node, which is now inside the list whenever `k` is more than 1.

### Cost

Each node is passed at most twice, once by the look ahead and once by the turn. That is O(n) time. Only a few node references are kept, so it is O(1) space.

Recursion works too, with one call per block. But 5,000 nodes with `k = 2` make about 2,500 nested calls, which can overflow the stack. The loop has no such limit.
