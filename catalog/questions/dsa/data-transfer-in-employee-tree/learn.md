## Pattern

Depth-first search on a tree from any node, with the neighbours in sorted order. A stack holds the neighbours that wait.

## Key insight

The parent is a neighbour like any child, so pick the tree up by the start. Then finish each neighbour's whole side before the next one, smallest first. Pushing the largest first puts the smallest on top, and everything on its side goes above the neighbours that wait.

## Questions that lead there

1. Show `question`. The data starts at the node with value 4. Which nodes can it move to first?
2. Which of them gets it, and which node comes third?
3. The value 9 is bigger than 6 and 8. Why does it come before them?
4. Imagine lifting the tree by the start. Where does the old parent hang now? Show `picked-up`, up to the lifted tree, then the sides.
5. How would you store the tree so that going up is as easy as going down?
6. Several neighbours are waiting. Which one do we need next: the one that has waited longest, or the newest?
7. Which structure gives back the last thing you put in? So which neighbour goes in first? Show `walk`, then step through it.
8. At a node in the middle of the walk, which neighbour must we leave out? Why is one enough in a tree?
9. The next query has the same start and another `k`. What can we reuse? Show `read-off`.
10. What if the walk went only to children? Show `only-down`.
11. How many walks are there at most, and what does each one cost?

## Traps

- **Walking only into children.** Ask whether the data can go up. Show the walk that only goes down, then let them run `rooted-trap`.
- **Taking the smallest value waiting anywhere.** Ask whether the current side is finished yet. Let them run `example-2`.
- **Sorting by node number.** Ask what the question compares, the number or the value. Let them run `example-4`.
- **Pushing the smallest neighbour first.** Ask which one is on top after the pushes. Let them run `example-1`.
- **Going back to the neighbour the data came from.** The walk never ends. Ask what the second node pushes in `two-nodes`.
- **Reading index k.** Places count from 1 and the list counts from 0. Let them run `example-3`.

## Prerequisites

- Trees: root, parent, children, and a parent array.
- Lists of neighbours, with each link stored both ways.
- Stacks: push, pop, and last in, first out.
