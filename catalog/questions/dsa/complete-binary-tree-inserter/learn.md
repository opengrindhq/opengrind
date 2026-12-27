## Pattern

Nodes kept in level order in a list, so a node's position alone tells where its parent and children are.

## Key insight

A complete tree has no gaps. So its nodes, numbered level by level from 0, fill positions 0, 1, 2 and on, and each parent's two children take the next two positions. The new node takes position k, the current count, and its parent is at (k - 1) / 2, rounded down. No search is needed.

## Questions that lead there

1. Show `question`. Where did the two new nodes go, and why only there?
2. With no cleverness at all, how would you find the first free spot? Show `search-again`, then step through the first insert.
3. Step through the second insert. Which looks did it repeat?
4. How many nodes does one insert read when the tree has 10,000 nodes?
5. After an insert, what has changed about where the next node goes? Could you have kept something?
6. Suppose you number the nodes level by level. What number does the next node get?
7. How do you put the nodes in that order once? Show `list-nodes`, then step through it.
8. Show `child-places` up to the first pair. Where do the children of position 1 go? And of position 2?
9. Going the other way, how do you get from 5 to its parent, and from 6? Show the last stage.
10. Show `insert-by-position`, then step through it. What decides left or right?

## Traps

- **Using k // 2 for the parent.** Ask for the parent of position 2. Let them run `example-2`: the second insert returns 4, and the answer is 7.
- **Forgetting to add the new node to the list.** Ask what k is on the next insert. Let them run `two-node-root`: the second insert returns 4, and the answer is 9.
- **Filling the right side first.** The returned value is still right, so ask what the tree looks like. Let them run `single-then-insert`.
- **Listing the nodes depth first.** Ask which node is at position 2. Let them run `wide-gaps`: the second insert returns 4999, and the answer is 1.
- **Retiring a parent after one child.** This is for a queue of nodes with room. Show the picture retired-early, or let them run `trap-root-takes-two`: the second insert returns 2, and the answer is 1.

## Prerequisites

- Reading a binary tree level by level.
- Arrays or lists, and integer division that rounds down.
