## Pattern

Note each change where it starts, then carry the changes down the tree in one pass from the top.

## Key insight

Every query that flips a parent flips its child too. So a child's value is its parent's value XOR the parity of the queries on the child itself.

## Questions that lead there

1. Show `question`. Which nodes does the first query flip? Which nodes would a query on node 3 flip?
2. How would you get the answer with no cleverness at all? Show `every-flip`, then step through it.
3. How many flips could that take with 100,000 nodes and 100,000 queries?
4. At its last step, count the orange boxes in node 5's column and in node 4's column. What decides whether a node ends at 1?
5. Does the order of the queries matter?
6. What is the least we could write down for one query? Show `own-flips`, then step through it. Before the second query on node 3, ask what will happen to its flip.
7. Think of the queries that reached node 2. Which of them reached node 5? Which other queries can reach node 5?
8. So how do you get node 5's value from node 2's? Show `pass-down`, then step through it. Before each step, ask for the new value.
9. Why is the parent always ready when we need it?

## Traps

- **Counting a repeated query once.** Ask what two flips of the same subtree leave behind. Let them run `double-flip`.
- **Using the parent's flip in place of its value.** Ask: "Does that hear about a query two levels up?" Let them run `root-only`.
- **Going from the last node up to the first.** The parent's value isn't worked out yet. Let them run `root-only`.
- **Setting a node to 1 whenever its parent is 1.** A flip of a 1 gives 0. Let them run `deep-chain`.
- **Flipping every subtree in full.** The answers are right, but the work is far too much. Let them run `large-few-targets`.
- **Visiting children that don't exist.** Ask what node 12's children would be when the tree has 12 nodes. Let them run `leaf-only`.

## Prerequisites

- A binary tree kept as numbers, where node `v` has children `2v` and `2v + 1`.
- XOR of two bits.
