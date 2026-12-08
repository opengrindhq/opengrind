## Pattern

Split and conquer. A sorted run becomes a balanced tree by making its middle value the root and building each half the same way.

## Key insight

Because the values are sorted, the middle value can be the root: everything before it fits on the left and everything after fits on the right. Splitting the count as evenly as possible keeps the two sides within one level of each other.

## Questions that lead there

1. Take three sorted values. Which one can be the root with a value on each side?
2. If the root is the first value, what does the right side look like with ten values?
3. Why does picking the middle keep both sides about the same height?
4. In a linked list, how would you find the middle? What does that cost each time?
5. Can you avoid finding the middle, if you already know how many nodes each side needs?
6. If you build the left side first, which list value is the next one?

## Traps

- **First value as root.** Ask whether the tree is balanced for a list of three values. Let them run `rising-trap`.
- **Equal values.** Ask whether repeated values should be kept or merged into one node. Let them run `all-equal-values`.
- **Empty list.** Ask what tree an empty list should give. Let them run `empty-list`.

## Prerequisites

- Binary search trees and in-order walks.
- Recursion that splits a problem into halves.
- Linked lists: walking them, and why they cannot be indexed directly.
