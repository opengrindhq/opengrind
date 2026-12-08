## Pattern

Answer for every node at once by passing counts from the bottom of the tree up to the top, instead of answering each node on its own.

## Key insight

A node's subtree is the node itself plus its children's subtrees. So its letter counts are its own letter added to the sum of its children's counts. Once the children are finished, each node's answer is ready, and its counts can be handed to its parent.

## Questions that lead there

1. For one node, how do you count the matching letters in its subtree?
2. If you did that for every node, how much work would a path of 100,000 nodes cost?
3. Could a node's subtree counts be built from its children's subtree counts?
4. In what order must the nodes be processed so that each child is finished before its parent?
5. How many numbers does each node need to keep, and why is that a fixed amount?

## Traps

- **Only direct children.** Ask: "Does a subtree stop at the children, or does it go all the way down?" Let them run `chain-same-trap`.
- **Edges listed child first.** Ask what the tree looks like if you assume the first number of every edge is the parent. Let them run `child-first-trap`.
- **Reading an answer too early.** Ask whether a node's counts are complete before its children have added theirs. Let them run `alternating-path`.

## Prerequisites

- Trees as graphs: adjacency lists, and a parent for each node when the tree is rooted.
- Walking a tree without recursion, using a stack.
- Counting letters with an array of 26 slots.
