## Pattern

Dynamic programming on a tree, from the leaves up: each node keeps one best total for every number of halvings above it.

## Key insight

The choices above a node reach it in one way only: how many of them were halvings. After 14 halvings nothing is left, so 15 totals per node cover every case.

## Questions that lead there

1. Show `question`. If the root takes the second way, which coins change?
2. What quick rule would you try first? Show `better-now`, then step through it. How many points did the root gain, and what did node 2 lose?
3. Show `only-the-count`, the tree first. Which nodes can change the coins in node 3?
4. Now show the four mixes. Which two leave the same number of coins? What do they have in common?
5. So what is the one number a node needs to know about the choices above it?
6. Coins are at most 10,000. How many halvings until every node is empty?
7. Say there are `d` halvings above a node, and it takes the first way. How many halvings sit above its children? And after the second way?
8. Which nodes must be finished before node 1 can choose?
9. Show `leaves-up`, then step through it. Before each step, ask for the first column: what does each way give, and which is larger?
10. At node 1, why does the second way read the child's row one column to the right?
11. Why is the answer the root's total for no halvings?

## Traps

- **Taking the better score at each node.** Ask what the second way costs the nodes below. Let them run `parent-greedy-trap`.
- **Halving only the node itself.** Ask: "How many halvings sit above the child now?" Let them run `chain-trap`.
- **Keeping too few counts.** Five are enough for the drawn example, but not for coins near 10,000. Let them run `random-tree`.
- **Taking the nodes in number order.** A parent can have a larger number than its child. Let them run `mixed-small`.
- **Walking the tree with recursion.** Ask how deep the calls go when the tree is one chain of 100,000 nodes.

## Prerequisites

- Turning a list of edges into a list of neighbours for each node.
- Walking a tree with a stack.
- Halving a whole number and rounding down, and how few halvings it takes to reach zero.
