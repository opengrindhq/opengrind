## Pattern

Pairing numbers over ordered turns, where a score depends on which numbers are already gone and on how far into the game we are.

## Key insight

What can still be earned depends only on which numbers are left, not on the order of the earlier turns. The turn number is set by how many numbers are gone. So each set of removed numbers only needs solving once, and its best total can be reused.

## Questions that lead there

1. Take the numbers 2, 4, 3 and 6. How many ways are there to pair them over two turns, and what does each way score?
2. Does the multiplier for the second turn depend on which pair went first, or only on how many turns have passed?
3. If two different opening turns leave the same numbers behind, can the best finish differ between them?
4. What could you store for each set of removed numbers, so you never work out the same finish twice?
5. For 14 numbers, how many sets of removed numbers are there, and how would you write one down compactly?
6. Given a table of best totals, which entry answers the question, and which earlier entries feed it?

## Traps

- **Largest gcd first.** The candidate takes the biggest gcd on turn 1, reasoning that it should earn the most. Ask: what multiplier does that gcd get, and what could it earn on a later turn? Let them run `biggest-gcd-first`.
- **Turn counted from zero.** The first turn scores nothing, so the multiplier starts at 0. Ask: what does the first pair multiply? Let them run `two-equal-pairs`.
- **Sorting first and pairing neighbours.** The candidate sorts the numbers and pairs the ones next to each other. Ask: why should the numbers with the biggest gcd be paired together? Let them run `biggest-gcd-first`.

## Prerequisites

- Greatest common divisor, and how to compute it.
- Setting, clearing and testing single bits in an integer.
- Filling a table from smaller cases, and reading the answer from the last entry.
