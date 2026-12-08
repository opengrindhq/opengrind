## Pattern

Counting strings by how many of each special letter they hold, updated one letter at a time.

## Key insight

A valid string only needs to know how many b's and c's it has so far, and there are at most six such combinations. Each new letter moves a count to a neighboring state, so the answer builds up from a small table without listing any string.

## Questions that lead there

1. How many strings of length n are there in total, before any limit?
2. Which letters are limited, and how many of each are allowed?
3. If you know how many strings of length k fall into each combination of b and c counts, how do the counts for length k plus one follow?
4. How many combinations of counts are there at most?
5. What happens to the answer when the count of strings gets very large?

## Traps

- **Typing the modulus wrong.** Ask which number the statement gives, and check your code uses exactly that one. Let them run `mod-wrap`.
- **Forgetting the modulo.** Ask what the answer should be once the count passes the modulus. Let them run `mod-wrap`.
- **Trying every string.** Ask how many strings of length 16 there are, and how long checking them all takes. Let them run `slow-sixteen`.

## Prerequisites

- Counting by cases without listing every case.
- Simple loops over a small table, and modular arithmetic.
