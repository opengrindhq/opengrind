## Pattern

A depth-first walk that hands each child a small summary of its path, one bit for each digit, instead of the path.

## Key insight

A path is good when at most one digit has an odd count. So one bit for each digit, flipped at each node, is all a leaf needs.

## Questions that lead there

1. Show `question`. Why can 2, 1, 1 be rearranged into a palindrome, and 2, 1, 3 not?
2. In a palindrome, which digits need a partner? How many can be without one?
3. So what must be true about how often each digit appears?
4. What is the simplest walk that checks this at every leaf? Show `copy-paths`, then step through it.
5. How many times was the root's digit copied? What would a chain of 100,000 nodes cost?
6. Does a count of 4 behave differently from a count of 2 at the leaf? So what is the least we must remember about each digit?
7. What happens to a digit's bit each time we pass that digit? Show `carry`, then step through it.
8. At the right child 2, the mask is 0. Why don't we count anything there?
9. How can we tell that a mask has at most one 1 without counting? Show `leaf-test`, then step through it.

## Traps

- **Allowing only even counts.** Ask what a palindrome can have in its middle. Let them run `digit-extremes`.
- **Allowing only a single 1.** Ask what the mask looks like when every digit has a partner. Let them run `example-3`.
- **Checking before the leaf's own flip.** Ask whether the leaf is part of its path. Let them run `leaf-trap`.
- **Checking at every node.** Ask where a path is allowed to end. Let them run `right-skew`.
- **Deep recursion.** Ask what a recursive walk does on a chain of 100,000 nodes. Let them run `chain-long`.

## Prerequisites

- Walking a binary tree depth first, with a stack or with recursion.
- Binary numbers, and what XOR and AND do to a bit.
