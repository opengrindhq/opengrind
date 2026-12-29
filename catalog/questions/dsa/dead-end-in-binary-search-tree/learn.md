## Pattern

Walk down a binary search tree handing each node the range of values that fit in its place, then judge the leaves. A set of all the values settles it too, with two lookups per leaf.

## Key insight

A leaf has room unless the values one below it and one above it are both used up. The nodes above the leaf already say so: they leave it a range, and a Dead End is a leaf whose range holds only its own value.

## Questions that lead there

1. Show `question`. Which nodes are leaves, and which values could go under the 7?
2. Now take the 4. Which values could go on its left, and which on its right?
3. So which two values decide whether a leaf has room?
4. How would you find out if those two are in the tree, with no cleverness? Show `walk-again`, then step through it.
5. How many looks is that when half of 100,000 nodes are leaves?
6. Every walk reads the same values. What could you keep from the first one? Show `look-up`, then step through it.
7. What should happen for a leaf that holds 1?
8. Go left from the root 5. What is the largest value that can sit there? Go right from the 3 below it. What is the smallest?
9. So which values fit in the place of the 4? Show `ranges`, then step through it.
10. What does the range look like when a leaf is a Dead End?

## Traps

- **Looking for 0 below a leaf of 1.** Ask whether any positive integer is smaller than 1. Let them run `leaf-one-trap`.
- **Checking every node, not only the leaves.** Ask whether a node with a child is ever judged. Let them run `rising-chain`.
- **Using only the parent's limit.** Ask which node stops the 4 from having a larger child. Let them run `example-1`.
- **Asking for one taken side instead of both.** Ask whether one free side is enough to have room. Let them run `two-step-right`.

## Prerequisites

- Binary search trees: smaller values to the left, larger ones to the right.
- Walking a tree with a stack.
- A hash set, for the version that stores the values.
