## Pattern

Greedy: settle the earliest position first, because the first difference decides which string is smaller.

## Key insight

Start the run at the first letter that can go down. Keep going while letters go down, and end before the next `a`, which would become `z`. If every letter is `a`, change only the last one.

## Questions that lead there

1. Show `question`. What happens to a `c` in the run? What happens to an `a`?
2. How would you find the answer with no cleverness at all? Show `every-run`, then step through it.
3. Look at the rows that start on an `a`. What does each of them put in the string?
4. Two rows start on a letter that goes down. Why does the earlier one win?
5. About how many runs are there for 300,000 letters?
6. So where should the run start? Show `one-run`, then step through it up to the step that settles the start.
7. The next letter can go down too. Should it join the run?
8. What happens if the run reaches the next `a`? Step to the end.
9. What if every letter is `a`? Show `only-a`, then step through it.

## Traps

- **Running on past the next `a`.** Ask: "What does that `a` turn into?" Let them run `stop-at-a`.
- **Returning an all-`a` string unchanged.** Ask whether doing nothing is allowed. Let them run `all-a-run`.
- **Changing only one letter.** Ask whether the letter after it could go down too. Let them run `repeated-b`.
- **Starting the run on a leading `a`.** Ask what comes first in the result. Let them run `leading-a-run`.

## Prerequisites

- Dictionary order: the first position where two strings differ decides.
- Walking through a string with an index, and replacing its letters.
