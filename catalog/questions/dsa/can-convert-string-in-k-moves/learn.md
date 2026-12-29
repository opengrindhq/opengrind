## Pattern

Counting by remainder: positions that need the same shift form one group, and each group is checked against its own moves.

## Key insight

A shift of 26 changes nothing, so the moves that give a shift of d are d, d + 26, d + 52 and so on. No move gives two different shifts, so each shift can be checked alone.

## Questions that lead there

1. Show `question`. How many shifts does each position need?
2. The last letter goes from y to b. How do you count its shifts?
3. What does a shift of 26 do to a letter? So which other moves act like move 1?
4. Two positions need the same shift. Can both get a move? Show `hand-out`, then step through it.
5. What made the last position fail?
6. If 100,000 positions all need the same shift, how much work is that?
7. Does it matter which of two equal needs gets move 1 and which gets move 27? So what is enough to remember? Show `tally`, then step through it.
8. For one shift, how many moves up to k can give it? Work it out for a shift of 3 and k = 28.
9. Show `compare`, then step through it. Why can each column be checked alone?
10. Change k to 29. What is the answer now, and why?

## Traps

- **One move per shift.** Ask which moves after move 1 also shift a letter by 1. Let them run `trap-second-round`.
- **Dropping the sign of the difference.** From y to x is not a shift of 1, since letters only move forward. Let them run `example-2`.
- **Leaving the difference negative.** Ask which move could shift a letter by −1. Let them run `typical-swap-pair`.
- **Counting the moves as k divided by 26.** That misses the first move of the shift. Let them run `edge-one-letter`.
- **Always adding one to k divided by 26.** That counts a move past k. Let them run `edge-no-move-for-shift`.
- **Skipping the length check.** Let them run `edge-length-differs`.

## Prerequisites

- Remainders after division, and how to keep them from going negative.
- An array of counts, one for each of a few possible values.
