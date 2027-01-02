## Pattern

Counting around a circle: keep one total, then wrap it into the number of places on the circle.

## Key insight

An R and an L cancel wherever they stand, so only the total matters. Totals four apart face the same heading.

## Questions that lead there

1. Show `question`. Which way do you face after each letter?
2. How would you follow any string with no cleverness at all? Show `turn-by-turn`, then step through it.
3. How many entries do the two lookups need, and what happens if one is wrong?
4. Look at the third step of `turn-by-turn`. What did the R do to the L just before it?
5. Would they still cancel with other letters between them?
6. So what single number could stand for all the turns read so far? Show `net-total`, then step through it.
7. What does a total below zero mean, and which heading does -1 face?
8. What happens to the heading after four turns the same way? Show `full-circle`, then step through it.
9. How do you turn any total, large or below zero, into a position in `NESW`?

## Traps

- **Using a remainder below zero as the position.** In C++, Java and JavaScript, `-1 % 4` is -1. Ask what position that is in `NESW`. Let them run `one-left`.
- **Dropping the sign.** Ask whether one left turn and one right turn end on the same heading. Let them run `one-left` again, or `seven-lefts`.
- **Reading the position straight from the total.** With seven right turns the total is 7, and `NESW` has no position 7. Let them run `example-3`.
- **Swapping the two turns.** Ask which way a left turn from N faces. Let them run `swapped-turns-trap`. A string that ends on N or S can't show this mistake.

## Prerequisites

- Reading a string one letter at a time.
- The remainder after a division.
