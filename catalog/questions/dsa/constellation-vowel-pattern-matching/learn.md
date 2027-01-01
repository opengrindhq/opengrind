## Pattern

One walk over the columns, where the first cell of each piece says how far to jump.

## Key insight

A step always starts at a divider or at the first column of a vowel. Jumping one column past a divider, or three past a vowel, keeps that true.

## Questions that lead there

1. Show `question`. How wide is a divider, and how wide is a vowel?
2. Look only at the top left cell. What does it tell you about the piece that starts there?
3. How could you read the whole grid by dealing with just its left end? Show `cut-front`, then step through it.
4. When you see a divider, why is it too early to write a `#`?
5. How many columns does each step copy? What does that add up to on 100,000 columns?
6. Does the grid ever change? What could you move instead of cutting it?
7. Show `walk`, then step through it. What does the second divider of the gap do, and why?
8. After a vowel, what goes wrong if you move on by only one column? Show `false-vowel`, then step through it.
9. What must you do at the end when the last column isn't a divider?

## Traps

- **Moving on one column after a vowel.** Two vowels that touch can hide a third shape between them. Let them run `example-2`, then `two-o`.
- **Writing a `#` for every divider column.** Ask how many a gap of five should give. Let them run `wide-gap-trap`.
- **Writing a `#` for a gap at either end.** Ask which two galaxies that `#` would stand between. Let them run `edge-dividers`.
- **Forgetting the last galaxy.** When no divider follows it, nothing in the loop finishes it. Let them run `single-e`.

## Prerequisites

- Reading a grid by row and column.
- Looking up a value by a text key.
- Building a string from a list of parts.
