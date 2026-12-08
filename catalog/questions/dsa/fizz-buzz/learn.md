## Pattern

Going through a range of numbers once and deciding each label from a few divisibility checks.

## Key insight

A number that is a multiple of both three and five has to be caught before the single checks. Put the combined case first, and each number lands in exactly one branch.

## Questions that lead there

1. For the numbers from one to fifteen, which ones get a label with more than one word?
2. If you check for three before you check for fifteen, which entries go wrong?
3. What should the first entry be when you start counting from one?
4. How do you decide that a number gets no word at all?
5. Can the same number match two of your checks, and how do you decide which one wins?

## Traps

- **The combined word.** Ask what label a multiple of both three and five should get. Let them run `fifteen-trap`.

## Prerequisites

- Remainders and divisibility.
- Building a list in order.
