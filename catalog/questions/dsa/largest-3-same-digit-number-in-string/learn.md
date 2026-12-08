## Pattern

A window of fixed size slides across a sequence, and you keep the best window you have seen.

## Key insight

Each good block is just three characters that match. Check every starting position once, and keep only the largest good block. You never need to remember the others.

## Questions that lead there

1. What is the smallest unit you can check for a good block?
2. How many starting positions does a string of length n have for blocks of three?
3. If you find a good block, what do you need to compare it with?
4. Does a run of four equal digits hold any good blocks? How many?
5. Can you return the first good block you find? When would that be wrong?

## Traps

- **Only exact runs.** Ask: "What is inside a run of four 4s?" Let them run `long-run-trap`.
- **Stopping at the first match.** Ask whether a bigger block could come later. Let them run `first-triple-trap`.
- **Dropping leading zeros.** Ask whether the answer should look like a number or like text. Let them run `zero-run`.

## Prerequisites

- Indexing into a string.
- Comparing two strings of the same length.
