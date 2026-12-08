## Pattern

One bottom-up walk that gives every node a number, where two nodes share a number exactly when their subtrees match, followed by a count of the numbers.

## Key insight

Two subtrees match when their roots hold the same value and their left children match and their right children match. So a node's number can be built from its value and its children's numbers alone. Once every subtree has a number, matching becomes a comparison of two integers, and no whole subtree is ever compared.

## Questions that lead there

1. How many pairs of subtrees would you compare if you checked every pair node by node?
2. When two subtrees match, what do their roots have in common?
3. If you already know whether the left children match and whether the right children match, what is left to check?
4. As you walk up the tree, can you give each new (value, left number, right number) combination a number of its own?
5. How can you tell that a subtree is a repeat without remembering every subtree you have seen in full?

## Traps

- **Matching only the first level.** Two subtrees can share a root and children values and still differ lower down. Let them run `deep-differs`.
- **Dropping the marks for missing children.** A list of values read in order can't say which side a child is on. Let them run `trap-shapes` too.
- **Reporting a repeat more than once.** A shape that appears three times is one answer, not two. Let them run `zero-one-fork`.

## Prerequisites

- Binary trees, and walking them bottom up.
- Dictionaries that count how often each key appears.
