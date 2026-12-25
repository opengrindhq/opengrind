## Pattern

Backtracking over a small grid, with one saved answer for each set of used dots and current dot.

## Key insight

The ways to finish a pattern depend only on which dots are used and which dot it stands on. The order of the earlier dots doesn't matter, so the answer can be saved and read again.

## Questions that lead there

1. Show `question`. Why does the left pattern count, and the right one not?
2. How would you count the patterns with no cleverness at all? How do you take a move back?
3. Which moves can have a dot in the way? Show `middle-dots`, then step through it. Stop on dot 1 and ask about 6 and 8.
4. How many first moves are blocked from a corner, from a side dot and from the centre?
5. One pattern goes 1, 2, 3 and another goes 2, 1, 3. Where can each go next? Show `same-finish`, then step through it.
6. So what must we remember about a pattern, and what can we forget?
7. Three dots are left. How many ways are there to add none, one, two or three of them? Show `finish-counts`, then step through it.
8. Why does a list move one place right when we move to a dot?
9. How do nine starting dots and a range of lengths become one number? Show `start-totals`, then step through it.
10. What is the answer when `m` is greater than `n`?

## Traps

- **No check on the middle dot.** Ask what lies between 1 and 3. Let them run `three-with-jumps`.
- **Only rows and columns checked.** Ask which dot the line from 1 to 9 passes over. Let them run `one-to-four-diagonal`.
- **A middle dot treated as blocked for ever.** Ask whether 2, 1, 3 is valid. Let them run `three-with-jumps`: the count comes out too small. Show the right pattern in the picture of two orders.
- **A move that slips between the dots treated as blocked.** Ask what lies exactly halfway from 1 to 6. Nothing does. Let them run `example-1`: it gives 40, not 56.
- **An empty range.** Let them run `range-empty`.

## Prerequisites

- Recursion, and trying a choice then taking it back.
- Holding a small set as the bits of one number.
