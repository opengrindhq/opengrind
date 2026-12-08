## Pattern

Write a tree as a list of values in an order that fixes its shape, then rebuild it in one pass with a stack.

## Key insight

A search tree is fixed by its preorder alone. The values seen so far that are still open form a stack; a new value closes the nodes smaller than itself, and the last one closed is the node it hangs under on the right.

## Questions that lead there

1. Two different search trees can have the same values in sorted order. What does that tell you about what the string must hold?
2. Does the string need markers for missing children, or does the search-tree rule already say where each value goes?
3. When a new value arrives, which earlier nodes can still take a child? How do you find them quickly?
4. A new value is smaller than the top node. Where must it go? A new value is bigger. Which node does it attach to, and on which side?
5. How many times can a node be pushed and popped in total?

## Traps

- **Rebuilding from sorted values.** Ask: "Do two different trees share the same sorted list?" Let them run `right-chain`.
- **Swapping the sides when a value closes a subtree.** Let them run `balanced-seven` and check where 3 went.
- **Dropping the new node from the stack.** Ask: "Can a later value still need this node as its parent?" Let them run `left-chain`.
- **Empty string.** Ask what the tree is when the input is empty. Let them run `empty-tree`.

## Prerequisites

- Binary search trees: left smaller, right bigger.
- Stacks, and tree traversal in preorder.
