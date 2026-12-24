## Pattern

Breadth-first search on a tree: a queue of waiting nodes, counted before each depth so the groups come apart.

## Key insight

Every node below the root is a child of a node one depth up. Read one depth left to right, add each node's children at the back, and the next depth lines up in order behind it. Count the line before taking anything, and you know where the depth ends.

## Questions that lead there

1. Show `question`, the tree first. Which nodes are at depth 2? Does any link lead from 2 to 3? Then add the groups.
2. With no cleverness at all, how could you collect only depth 2? How often would that plan look at the root of a tree 1000 deep?
3. Suppose you hold all of depth 1 in order: 4, 5, 8. Where is every node of depth 2? Could one have a parent somewhere else?
4. Read 4, then 5, then 8. In what order do you find the nodes of depth 2? So at which end of the line do children join, and from which end do you take?
5. Show `count-then-take` and step to the point where 4 is taken. The line holds 5, 8, 1 and 2. Which of these belong to the group being filled?
6. What could you have counted before taking 4 that tells you when to stop? Step through the rest.
7. When 8 is taken, what is left in the line? Why is that always the whole next depth?
8. What if the node added last left first? Ask for the group at depth 1, then show `stack-order` and step through it.
9. How many nodes can the line hold at once, and which shape of tree does that?

## Traps

- **Losing the third child.** Ask how many children a node can have here. Let them run `wide-root`, where code that adds two children loses the 4.
- **Reading siblings backwards.** Ask which child a stack gives back first. Let them run `two-in-a-row`, where the group at depth 1 comes out as 3, 2.
- **No count before taking.** Ask how the code knows that a depth is over. Let them run `example-1`, where taking until the line is empty puts all seven values in one group.
- **Empty tree.** Ask what the line holds when there is no root. Let them run `no-nodes`, where code that adds the missing root anyway stops with an error.

## Prerequisites

- Trees: a node, its list of children, and its depth below the root.
- A queue, a line where the first in is the first out.
- A stack, where the last in is the first out.
