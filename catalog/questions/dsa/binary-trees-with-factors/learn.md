## Pattern

Count the ways to build each value from smaller values, then add them up.

## Key insight

A tree's count depends only on its two children's counts. Children are smaller values. If you count in sorted order, each child is finished before it is used.

## Questions that lead there

1. How many trees can a value make if it has no children?
2. For a value like 12, which pairs of listed values multiply to it?
3. If you know how many trees 2 and 6 have, how many trees does 12 get from that pair?
4. Does the tree with 2 on the left count the same as the one with 2 on the right?
5. Can a value be the product of itself and itself?
6. In what order must you visit the values so each count is ready when it's needed?

## Traps

- **Counting pairs once.** Ask whether swapping left and right makes a different tree. Let them run `unordered-trap`.
- **Skipping the square.** Ask whether 36 can be made from two 6s. Let them run `square-of-six`.
- **Using input order.** Ask what happens when a large value comes before its factors in the list. Let them run `order-trap`.

## Prerequisites

- Recursion on trees, and what a binary tree's children are.
- Counting with a table of results so no value is computed twice.
- Modular arithmetic, and why a product of two large counts needs a wider type.
