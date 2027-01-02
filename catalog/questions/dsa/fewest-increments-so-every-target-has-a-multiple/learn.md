## Pattern

Dynamic programming over subsets: one box for each set of targets served, filled one number at a time. The set is stored as a bitmask.

## Key insight

One number can serve a whole group of targets by stopping at a multiple of the group's least common multiple. What later numbers can do depends only on which targets are already served, so keep only the fewest moves for each set.

## Questions that lead there

1. Show `question`. Which targets does 12 serve before any move?
2. How many moves does 7 need to serve 2? How many to serve 5?
3. What if 7 has to serve both? Which numbers are multiples of 2 and of 5?
4. How could you be sure of the best plan with no cleverness at all? Show `every-way`, then step through it.
5. How many ways is that for 50,000 numbers and 4 targets?
6. Two plans have used the same numbers and served the same targets. Which one do you still need?
7. So what should we remember after each number? How many sets can 4 targets make?
8. Show `every-set`, then step through it. Why does each number start from a copy of the row before?
9. Why does every arrow start in the row from before this number, never in the row being filled?
10. How would you store a set of targets in one integer?

## Traps

- **A number of its own for each target.** Ask whether 7 could stop somewhere that serves both targets. Let them run `one-number-two-targets`.
- **Reading and writing the same row.** One number then takes two groups and is counted at two values. Let them run `shuffled-list`.
- **Multiplying the targets instead of taking the least common multiple.** Ask for the smallest multiple of both 4 and 4. Let them run `repeated-target`.
- **Charging a full lap when the number is already a multiple.** Subtracting the remainder from the multiple then gives the whole multiple, not 0. Let them run `already-served`.

## Prerequisites

- Remainders, and the greatest common divisor of two numbers.
- Reading and setting single bits of an integer.
- Dynamic programming on a small table.
