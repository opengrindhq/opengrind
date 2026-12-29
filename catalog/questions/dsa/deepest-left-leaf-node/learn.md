## Pattern

A walk over a tree that finishes one whole layer before the next, with each node carrying a flag from its parent.

## Key insight

Layers are read in order of depth, so a layer that has a left leaf replaces the answer, and a layer with none leaves it alone.

## Questions that lead there

1. Show `question`. Which leaves are left leaves? What did you have to look at to decide?
2. If you hold only the node itself, can you tell that it is a left child? Who can tell you?
3. With no cleverness, how would you find the largest left leaf at depth 3 alone? What about every other depth?
4. Show `walk-per-depth`, then step through it. Which nodes does each walk pass again? When may it stop?
5. A walk has just reached every node of one layer. Where are the nodes of the next layer?
6. So while you read a layer, what two things do you do with each node?
7. Show `level-by-level`, then step through it. The layer of 2, 7 and 3 is done. Why does 7 replace 9?
8. The last layer holds only 1. What should happen to `best`?
9. Two left leaves share a layer. Which one do you keep? Show `first-left-leaf` if they keep the first.
10. How many times is each node read? Which tree makes a layer longest?

## Traps

- **Counting a right leaf.** Ask: "It has no children, but which side is it on?" Let them run `right-leaf-trap`, where the deepest leaf is a right child.
- **Clearing the answer on a layer with no left leaf.** Ask what the last layer should do when it has none. Let them run `mostly-right`.
- **Keeping the first left leaf of a layer.** Ask what decides between two at the same depth. Let them run `tie-first-trap`.
- **Letting a larger, shallower leaf win.** Ask which comes first, depth or value. Let them run `example-4`, where the shallow left leaf holds 9.
- **Walking from the root for every depth.** Ask how many layers a chain has. Let them run `left-chain`.

## Prerequisites

- Binary trees: a node, its left and right children, a leaf, and depth.
- A list you read in order while you build another one.
- Keeping the largest value seen so far.
