## Pattern

A walk over a tree that finishes one whole depth before it starts the next, building each depth from the one before.

## Key insight

Every node below the root is a child of a node one depth up. So the nodes of one depth are enough to find the next. Read them left to right, add each one's left child before its right, and the next depth comes out already left to right.

## Questions that lead there

1. Show `question`, the tree first. Which nodes are at depth 1? Is anything in the tree linking node 2 to node 9? Then add the groups.
2. With no cleverness at all, how could you collect just the nodes at depth 1? Show `depth-scan`, then step through it.
3. How many times does that plan look at node 8? How many walks does a chain of 2000 nodes need?
4. Suppose you hold every node at depth 1, in order. Where are the nodes at depth 2?
5. Could a node at depth 2 have a parent that is not at depth 1?
6. You read node 2, then node 9, and add each one's children. Why do node 2's children come first? Which child of one node goes first?
7. Show `level-queue`, then step through it. At the second step, what is in `next_level`, and in what order? When does the walk stop?
8. How much do you hold at once, and which shape of tree makes that largest?

## Traps

- **Reversed groups.** Ask: "Which child goes into the next list first?" Let them run `sibling-order`, where a walk that visits right children first gives `[30, 20]`.
- **Missing a right child.** Ask: "Is a node that is only a right child still a node?" Let them run `right-spine`.
- **A walk from the root for every depth.** It is correct, but slow on a tall tree. Ask how many times each node is looked at. Let them run `deep-chain`.
- **Empty trees.** Ask what the answer is with no nodes. Let them run `example-3`.

## Prerequisites

- Binary trees: a node, its left and right children, and its depth below the root.
- Reading a tree written as a list one depth at a time, with `null` for a missing child.
- A list built by adding at the back, read from the front.
