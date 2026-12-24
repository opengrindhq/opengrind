## Pattern

Write a search tree in preorder, each node before its children. Rebuild it in one pass with a stack of the nodes whose left side can still grow.

## Key insight

The search-tree rule and the preorder list fix the shape together, so missing children need no markers. A left side is written in one block. So a value larger than an open node ends that node's left side for good, and the value hangs on the right of the last node it closed.

## Questions that lead there

1. Show `question`. What must the string tell a new codec, besides the values?
2. Can two different search trees have the same values in sorted order? What does that say about writing them sorted?
3. Suppose each node is written before its children. Show `write`, then step through it. Why does 7 wait on the stack while 2 and 3 are written?
4. The string says nothing about missing children. Which rule could tell us where each value goes?
5. Show `insert`, then step through it. Why is a value's parent always in the tree already?
6. How many comparisons does that take in all when the tree is one long chain?
7. After 5 and 2, the value 3 arrives. Can anything later still go on the left of 2? Why not?
8. So which nodes are worth keeping? Show `open-nodes`, then step through it.
9. The value 7 closes both 3 and 5. Why does it hang from 5 and not from 3?
10. When nothing closes, where does the value go?
11. How many times can one node go on the stack, and come off it?

## Traps

- **Writing the values in sorted order.** Ask: "Can a chain and a balanced tree give the same sorted list?" Let them run `right-chain`.
- **Closing only one node.** A value must keep closing while the top node is smaller. Let them run `balanced-seven` and look for 3.
- **Hanging the value on the wrong side when nothing closed.** Ask how it compares with the top node. Let them run `left-chain`.
- **Leaving the new node off the stack.** Ask: "Can the next value go under this one?" Let them run `left-chain`.
- **No check for the empty string.** Ask what the first value is when the tree is empty. Let them run `empty-tree`.

## Prerequisites

- Binary search trees: smaller on the left, larger on the right.
- A stack: the last item put on is the first to come off.
- Splitting a string on a separator and joining a list into one.
