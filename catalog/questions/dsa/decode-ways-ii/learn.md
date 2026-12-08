## Pattern

Count by prefix. The number of ways for each prefix depends only on the two shorter prefixes before it.

## Key insight

The last piece of a decoding is either one character on its own, or the last two characters as a two-digit code. So the count for a prefix is the count one shorter, times the single-letter options for the new character, plus the count two shorter, times the two-digit options for the last pair. A star only changes how many options each step has, so two running counts carry the whole calculation.

## Questions that lead there

1. Take a string with no stars. How does the count for a prefix relate to the count for the prefix one shorter?
2. When can the last two characters form one letter? Can a zero ever stand alone?
3. What changes when a character is a star?
4. So which earlier counts does each new step need?
5. How much memory do you need to keep those counts?

## Traps

- **Counting only one code for a star.** Ask: "Which two-digit codes end with a 5, and which digits can the star be?" Let them run `star-five`.
- **Letting a star after a 1 be a 0.** Ask: "Is 0 a valid digit for the star?" Let them run `eleven-star`.
- **A star after a 2.** Ask: "Which of 21 to 29 are valid codes?" Let them run `two-star-three`.
- **A zero standing alone.** Ask: "Can a 0 be a letter by itself?" Let them run `lone-zero`.

## Prerequisites

- Counting with a recurrence over a string.
- Modular arithmetic: reducing a sum as you go.
