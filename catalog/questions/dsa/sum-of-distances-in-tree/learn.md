## Pattern

Rerooting on a tree: work out the answer for one root, then move it across one edge at a time.

## Key insight

Crossing an edge brings every node on the far side one step closer and takes all the others one step further. So a child's total is its parent's total, plus the nodes that got further, minus the nodes that got closer. The nodes that got closer are the child's subtree, and one pass counts every subtree.

## Questions that lead there

1. Show `question`. How do you get the total for node 1? And for node 0?
2. How would you fill in every total with no cleverness? Show `every-start`, then step through it.
3. How many node visits is that for 30,000 nodes?
4. Compare the rows for nodes 0 and 1. By how much does each distance differ?
5. Show `one-edge` at its first stage. If you cross to node 1, which nodes get closer, and which get further?
6. Now show the rest of `one-edge`. What two counts turned one total into the other?
7. Hang the tree from node 0. Which nodes lie on the far side of the edge above a node? How could one pass count them all? Show `count-below`, then step through it.
8. Which one total do you need first, and what do you already have that adds up to it?
9. In what order can the other totals be worked out? Show `reroot`, then step through it.
10. When does a total go down as you move, and when does it go up?

## Traps

- **Working out the totals in number order.** Ask whether a parent's total always exists before its child needs it. Let them run `shuffled-path`.
- **Swapping the signs.** Ask: "You move towards most of the nodes. Should the total grow?" Let them run `example-1`.
- **Forgetting to count the node itself in its size.** Ask how many nodes lie beyond the edge above a node with nothing under it. Let them run `two-nodes`.
- **Walking with recursion.** Ask how many nested calls a line of 30,000 nodes needs. It passes here, because this app allows very deep calls. Plain Python stops at about 1,000.

## Prerequisites

- Trees as lists of neighbours, and what a parent, a child and a root are.
- Breadth-first search, which reaches the nearest nodes first.
