## Pattern

A post-order walk of a tree: each node works out its own number from its children's numbers. Here the number is the height, and it says which list the node belongs in.

## Key insight

A node becomes a leaf only when its slower child has gone. So the number of rounds it waits is one more than the larger of its children's numbers, and a leaf waits none. That number is the node's height, so one walk that finishes both children first can file every node without cutting anything.

## Questions that lead there

1. Show question. Which nodes go in the first round? Do they sit at the same depth?
2. What is the most direct way to get every round? Show rounds, then step through it.
3. Look at the grid of nodes walked. How often is the root walked, and how often is it cut?
4. Can we find a node's round without playing the rounds out? How many rounds does a leaf wait? Then show waits up to the leaves.
5. How long does a parent with one leaf below it wait, and why? Then show the parent with one child.
6. Node 2 has one child that goes at once and one that waits. Which of them decides? Now show the parent with two children, then the root.
7. So what must be known before a node can be filed? In what order should the walk handle a node and its two sides?
8. What should a missing child count as, so that a leaf comes out at 0?
9. Show one-walk, then step through it. Why does each list read left to right?
10. Can a node ever need a list whose number is more than one past the last list?

## Traps

- **Grouping by depth from the root.** Ask whether two leaves at different depths go in the same round. Let them run `uneven-depth`.
- **Following only the left side.** Ask which child a parent must wait for. Let them run `right-taller`.
- **Walking the right side first.** Ask which leaf a round lists first. Let them run `two-leaves`.
- **Cutting a parent in the same round as its children.** This one is in the walk per round, when the leaf check comes after the children are cut. Ask when a node must have no children to count as a leaf. Let them run `example-1`.

## Prerequisites

- Recursion over a binary tree, using what each call returns.
- Reading a tree written in level order, with gaps for missing children.
