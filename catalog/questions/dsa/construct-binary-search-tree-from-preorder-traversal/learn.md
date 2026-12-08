## Pattern

Read the listing in order and let each value's place come from the values already placed above it.

## Key insight

The first value is the root. Every later value is either below the root, so it lies on the left, or above it, so it lies on the right. Once you know a subtree's allowed range, the next value either fits in it or belongs to an ancestor. Either way, a single pass in order is enough.

## Questions that lead there

1. Which value in the listing must be the root? Why?
2. After the root, what do the values look like? Are they mixed, or in two blocks?
3. How would you find where the left block ends?
4. If you insert the values one at a time, would the shape come out right? What does it cost?
5. Can a subtree know, from the values alone, whether the next value belongs to it?
6. What limits does a left child get, and what limits does a right child get?

## Traps

- **Stopping the search one value short.** Ask what the split should be when every value after the root is smaller. Let them run `descending-pair`.
- **Giving the left subtree the parent's upper limit.** Ask what stops a value above the parent from landing on the left. Let them run `mixed-tree`.
- **Sorting the values and building a balanced tree.** Ask whether the listing order tells you anything the sorted order does not. Let them run `ascending-chain`.

## Prerequisites

- Binary search tree order: smaller values left, larger values right.
- Preorder traversal: node, left, right.
- Recursion on a tree, passing extra information down.
