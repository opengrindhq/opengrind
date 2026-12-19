## Pattern

Reading a search tree smallest first, by visiting each node between its left side and its right side, and stopping as soon as the count reaches k.

## Key insight

Every value in a node's left side is smaller, and every value in its right side is larger. So a walk that does the left side, then the node, then the right side meets the values in sorted order, and the k-th node it counts is the answer.

## Questions that lead there

1. Show `question`. Which value is the smallest, and where in the tree does it sit?
2. How would you answer with no cleverness at all? Show `collect-all`, then step through it.
3. In what order did the values get written down? Why can't you stop early?
4. How much work is that, and does it change when k is 1?
5. Pick any node. Where are all the values smaller than it? Where are the larger ones?
6. So in sorted order, what comes just before a node, and what comes just after it?
7. If you walk the left side, then count the node, then walk the right side, in what order do you meet the values? When can you stop?
8. To come back up from a left side, what must you remember? Show `walk-in-order`, then step through it.
9. When a node comes off the top of the pile, why can nothing smaller still be waiting?
10. Which nodes did the walk never touch, and why can it skip them?

## Traps

- **Visiting the node before its left side.** Ask where the root's value falls in sorted order. Let them run `preorder-trap`.
- **Keeping k the same when going right.** Ask how many smaller values were already passed on the left and at the node. Let them run `offset-trap`.
- **Counting a node when it goes on the pile.** Ask whether a node on the pile has had its left side counted yet. No test catches this one, so step through the walk picture again and watch when the count rises: only when a node comes off the pile, never when it goes on.
- **Counting from zero.** Ask what k = 1 should return. Let them run `single-node`.

## Prerequisites

- Search trees: which side holds the smaller values.
- A stack, used as a pile of nodes to come back to later.
