## Pattern

A string that must be split into mirrored halves. Each letter needs a partner, except at most one in the middle.

## Key insight

A palindrome can hold at most one letter without a partner. Pairs of equal letters cost nothing.

## Questions that lead there

- What does a palindrome look like from its middle outward?
- Which letters are left over once every pair is matched?
- Does one repeated letter settle the question?

## Traps

- `even-pairs` breaks a solution that demands exactly one unpaired letter.
- `repeat-not-enough` breaks a solution that answers yes after any repeat.
- `empty-text` breaks the same solution, since an empty string is already a palindrome.

## Prerequisites

- Using a set to track what has been seen.
- Reading a string one letter at a time.
