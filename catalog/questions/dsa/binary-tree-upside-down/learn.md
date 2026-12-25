## Pattern

Re-linking a tree along its left side with recursion: turn the left child's side first, then hang the node under it.

## Key insight

A turn writes into the left child's two slots. Start at the bottom, where both slots are empty, and every turn leaves the next pair of slots empty too. So no link is ever lost.

## Questions that lead there

1. Show `question`. Which node ends up at the top?
2. Show `before-after`. Which way does the blue chain run now, and through which links?
3. Where did each orange node go?
4. So when we turn one node, which two links does its left child get?
5. What if we turn the root first? Show `top-first` up to the links as given. Are the left child's two slots free?
6. What happens to the nodes that were in those slots? Now step to the end of `top-first`.
7. Where on the left side is there a node with both slots empty?
8. Which call reaches that node first, and what should it return? Show `turn-up`, then step through it.
9. Stop at the third step. Which old link makes a loop, and what must we do about it?
10. After a node is turned, why is it ready for the node above it?
11. How many calls are waiting when we reach the bottom?

## Traps

- **Turning only the root.** Ask what happens to the nodes below the left child. Let them run `spine-three`.
- **Keeping the old left link.** Ask what the old root still points at after it has moved. Let them run `balanced-three`, where the two nodes lead to each other for ever.
- **Dropping a right child.** Ask where each node's old right child goes. Let them run `mixed-spine`.
- **Returning the left child, not what the call returned.** Ask which node every call must hand up. Let them run `chain-four`.

## Prerequisites

- Binary trees, and what a node's left and right links hold.
- A function that calls itself on a child, and what happens after that call returns.
