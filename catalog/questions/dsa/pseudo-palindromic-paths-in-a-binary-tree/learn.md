## Pattern

A property of every root-to-leaf path that depends only on how many times each value appears, carried down the tree as the walk goes.

## Key insight

Only the parity of each digit's count matters for a palindrome, and at most one count may be odd. So each digit can be one bit in a mask, flipped as you pass it. At a leaf, the path is good when the mask has at most one bit set.

## Questions that lead there

1. What must be true about the counts of a list of digits for it to be rearranged into a palindrome?
2. Does the order of the digits matter, or only how many times each one appears?
3. Does a count of 4 behave differently from a count of 2 for this rule?
4. How can one number store, for each digit, whether its count so far is odd?
5. What happens to that number when you pass a node with the digit 7, and then another 7?
6. At a leaf, what does the number look like for a good path?

## Traps

- **Requiring every count to be even.** Ask what a palindrome does with its middle digit. Let them run `digit-extremes`.
- **Leaving out the leaf's digit.** Ask whether the leaf is part of the path. Let them run `leaf-trap`.
- **Deep recursion.** Ask what happens to a recursive walk on a 100,000-node chain. Let them run `chain-long`.

## Prerequisites

- Depth-first walks over a binary tree, with a stack or recursion.
- Bitwise XOR and bit tests.
