## Pattern

Count the letters, then try every answer over the small alphabet with a running total (prefix sum).

## Key insight

Two strings in strict order always have a line between them in the alphabet. There are only 25 places for it, and once it is fixed, the letters that must change are exactly the ones on the wrong side.

## Questions that lead there

1. Show `question`. Which of the three rules is easiest to price, and how?
2. Say every letter of `a` comes before every letter of `b`. Where could you draw a line in the alphabet?
3. The line is fixed. Which letters of `a` must change? Which letters of `b`?
4. Show `reread`, then step through it. What do the red letters do as the line moves?
5. Now `b` goes first, with the same line. Which letters change?
6. Can the line go after `z`?
7. How many times did we read the strings? What did we need from each reading?
8. Show `sweep`, then step through it. When the line moves one letter later, which counts change sides?
9. What happens to the cost when the line passes a letter that neither string has?

## Traps

- **Letting both strings keep the letter on the line.** Ask: "Is the rule strict?" Let them run `touching-letters`.
- **Trying only the order with string a first.** Ask what happens if the two strings are swapped. Let them run `zz-and-a`.
- **Drawing a line after the letter z.** Ask which letters are left for the later string. Let them run `line-after-z`.
- **Forgetting the third rule.** Ask what two strings that are already all the letter q should cost. Let them run `same-letters`.

## Prerequisites

- Counting letters in an array of 26.
- Keeping a total as you move along a list.
