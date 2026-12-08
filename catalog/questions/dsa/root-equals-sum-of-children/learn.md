## Pattern

Read a small, fixed shape of data and compare two derived values.

## Key insight

With exactly three nodes, the question is one sum and one equality. Both children count, and the test is equality, not size.

## Questions that lead there

1. Which two node values does the question involve? Where does each one sit in the tree?
2. If you ignore one of the children, what cases do you get wrong?
3. What does the question ask about the top value: that it equals something, or that it is bigger?
4. How do you get the total of the two children?
5. Do negative values need any special handling?
6. What single comparison finishes the job?

## Traps

- **Only the left child.** Ask what the right child contributes. Let them run `left-only-trap`.
- **At least instead of equal.** Ask whether bigger means the same. Let them run `at-least-trap`.

## Prerequisites

- Reading values from a tree node's children.
- Integer addition with negative numbers.
