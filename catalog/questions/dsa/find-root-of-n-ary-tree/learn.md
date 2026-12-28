## Pattern

Every node but the root shows up twice: once at its own entry and once in its parent's. Add one, take away the other, and only the root is left.

## Key insight

A node with a parent is added once and taken away once, so it leaves nothing in the total. The root is added and never taken away. The total ends as the root's value, whatever the order of the entries.

## Questions that lead there

1. Show `question`. How do you tell where one entry ends and the next begins?
2. In the drawing, the root is at the top. What is true of the root in the list, and of no other node?
3. How would you find it with no cleverness at all? How much reading is that for 10,000 nodes?
4. What could you store to avoid searching the list again for each node? How much memory does it take?
5. Leave out the counts. How many times does each node's value appear in the list? How many times does the root's?
6. What could you do with the two appearances of a value so that they leave nothing behind?
7. Show `cancel`, then step through it. Why does the total go below zero, and why is that fine?
8. Stop when node 5 turns green. What did 5 add to the total in the end?
9. At the last step, which node is green with no cross? Why must it be the root?
10. Would the answer change if the entries came in another order?
11. The root is at the top. Does that mean it has the most children? Show `most-children`, then step through it.

## Traps

- **Picking the node with the most children.** Ask: "Can a node below the root have more children than the root?" Step through the picture of this idea, or let them run `most-children-trap`.
- **Trusting the first entry.** The root's entry can be anywhere. Let them run `two-nodes-leaf-first`.
- **Moving on by 2 each time.** The children are then read as new entries. Ask: "How long is an entry with two children?" Let them run `example-1`.
- **Adding the counts too.** A count is not a node. Ask: "Which numbers in the list are node values?" Let them run `two-nodes-root-first`.

## Prerequisites

- Walking a list with a position that moves by different amounts.
- What a root, a parent and a child are in a tree.
