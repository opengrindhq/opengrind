## Pattern

A walk over a tree that finishes one whole level before it starts the next, and returns the total of the last one.

## Key insight

While you add up a level, collect its children: they are the whole next level. If there are none, the level you just added is the deepest, every node on it is a leaf, and its total is the answer.

## Questions that lead there

1. Show `question`, the tree first. Which nodes are leaves? Which of them are the deepest?
2. Look at node 8 alone. Can you tell from that node whether it is one of the deepest leaves?
3. With no cleverness at all, how could you find the total at each depth? How would you know when to stop? Show `walk-per-depth`, then step through it.
4. Which nodes does every walk pass again? What does that cost on a chain of 10,000 nodes?
5. Suppose you hold every node at depth 2. Where are the nodes at depth 3?
6. Show `collect-below` at its start, then step through it. When node 9 is added, what is in below, and why does it wait there?
7. After node 8 is added, below holds two nodes. What does that say about this level?
8. Show `last-total`, then step through it. Why is each earlier total dropped, and why is the last one kept?
9. The code never asks whether a node is a leaf. Why is that safe on the last level?
10. How many times is each node collected? Which shape of tree makes the lists longest?

## Traps

- **Adding every leaf.** Ask: "Is this leaf at the greatest depth?" Show the picture of adding every leaf and step through it. Let them run `trap-leaves-two-depths`, where it returns 6 and the answer is 4.
- **Returning only the last node reached.** Ask what happens when two leaves share the greatest depth. Let them run `trap-two-leaves`, where it returns 3 and the answer is 5.
- **Not starting a new total for each level.** Earlier levels then stay in the sum. Let them run `example-2`, where it returns 18 and the answer is 4.
- **Collecting a missing child.** Ask what is in the list when a node has only one child. Let them run `example-3`, where reading the missing node's value fails.

## Prerequisites

- Binary trees: a node, its left and right children, and its depth.
- A list used as a waiting line: add at the back, read from the front.
