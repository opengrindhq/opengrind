## Pattern

Try each place to cut, and notice that moving the cut by one character changes the score by a small, known amount.

## Key insight

A cut has two parts. Moving the cut past one character changes only that character's contribution: a zero joins the left part, and a one leaves the right part. Count the ones once, then update as the cut moves.

## Questions that lead there

1. For one cut, which characters does the score count, and on which side?
2. How many cuts are there in a string of length n?
3. If you move the cut one character right, what changes in the score? Does anything else change?
4. Could you know the right side's ones without recounting them each time?
5. Which cut do you keep, and how do you keep it?

## Traps

- **Counting only the zeros.** Ask what the score says about the right side. Let them run `zero-then-ones`.
- **Counting the boundary character twice.** Ask which part the character just before the cut belongs to. Let them run `one-zero`.

- **Allowing an empty part.** Ask whether a cut before the first character or after the last is allowed. Let them run `ones-then-zero-pair`.

## Prerequisites

- Reading a string by index.
- Counting characters in a string.
- Keeping a running total and a running best.
