## Pattern

A property of a tree's whole shape, checked by reading it level by level with the missing children included.

## Key insight

Read the tree level by level, left to right, and read each missing child as a gap. In a complete tree every node comes before the first gap. So one node read after a gap proves the tree is not complete.

## Questions that lead there

1. Show `question`. Which levels must be full, and where may the empty spots be?
2. Can you tell by looking at one node and its children? What could go wrong elsewhere on its level?
3. Suppose we number the spots from 1, level by level, as if none were empty. If a node is number `p`, what are its children's numbers?
4. A tree has 4 nodes and no gap. Which numbers do they get? What does a node numbered 5 tell you? Show `numbers`, then step through it.
5. That needs a count first. What do you see if you only read the spots in order, empty ones too?
6. In a complete tree, what can come after the first gap? Show `only-gaps`, then step through it.
7. What has to join the waiting line so that the walk reads the gaps?
8. What settles the answer the moment you read it? Show `node-after-gap`, then step through it.
9. Why is one flag enough to remember the gaps?

## Traps

- **Requiring a perfect tree.** Ask: "Must the last level be full?" Let them run `missing-last-leaf`.
- **Checking each node on its own.** Ask: "Every node here looks fine by itself. What about the spots before it on its level?" Let them run `right-gap-trap`.
- **Stopping at the first gap.** Ask: "What have you not read yet?" Let them run `right-only`.
- **Leaving missing children out of the queue.** Ask: "When does your flag ever turn on?" Let them run `right-gap-trap`.
- **Numbering from 0.** Ask: "What number does the root's left child get?" Let them run `right-only`.

## Prerequisites

- What a binary tree's levels are, and what a full level looks like.
- A queue: items join at the back and leave from the front.
- For the numbering, simple recursion on a tree.
