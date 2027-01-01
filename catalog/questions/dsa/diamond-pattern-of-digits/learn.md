## Pattern

A drawing built one line at a time, where each line depends only on its distance to the middle line.

## Key insight

Each step away from the middle line takes one cell off each end. So a line at distance `pad` starts with `pad` spaces and keeps `n - 1 - pad` digits on each side of its middle digit.

## Questions that lead there

1. Show `question`. How many lines are there, and how many digits are on the middle one?
2. What stands to the left of the digits, and what stands to the right?
3. Start with a blank square. How could one cell tell whether it is inside the diamond? Show `ask-every-cell`, then step through it.
4. Which cells in that picture were filled for nothing?
5. Within one row, which of the two distances stays the same?
6. Go one line up from the middle line. What changes at its left end, and at its right end?
7. So for a line at distance 2, how many spaces does it have? How many digits are on each side of the middle one?
8. Show `line-by-line`, then step through it. Why does the lower half need no code of its own?
9. What digit comes after 9, and how do you get it from the position? Let them answer, then show `past-nine`.

## Traps

- **Writing 0 after 9.** The count modulo 10 has ten values, and the pattern has nine. Ask what the tenth digit of a line is. Let them run `n-6`, the first size that shows it.
- **Writing 10 after 9.** Turning the position plus one into text works up to nine digits, then writes two characters. Let them run `n-6`.
- **One space too many.** A line padded by its distance plus one keeps the shape but shifts it. The middle line then starts with a space. Let them run `single-row`, where the answer has no space at all.
- **Spaces after the digits.** The line looks right on screen, but the string is longer. Let them run `example-1`.
- **Building the middle line twice.** One loop for the top half and one for the bottom half can both include it. Let them run `single-row`, which should give one line.

## Prerequisites

- Loops, and a loop inside another.
- The remainder operator `%`.
- Joining characters into a string.
