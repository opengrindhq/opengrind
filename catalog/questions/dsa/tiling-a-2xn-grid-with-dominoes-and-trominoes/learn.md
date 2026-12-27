## Pattern

Count arrangements by how they start. Each start leaves a smaller strip, whose count is already known. This is dynamic programming along a line.

## Key insight

The leftmost column is covered by a domino, a square, or an L. An L forces a second L beside it, and the pair can lie two ways. So each count is the one before it, plus the one two back, plus twice the one three back.

## Questions that lead there

1. Show `question`. Can you list every tiling of a strip 2 columns wide? What about 1 column?
2. Look only at the leftmost column. Which pieces can cover it?
3. Start with a domino. What shape is left? And after a square?
4. Now start with an L. Show the first strip of `notch`. What can cover the tinted cell, and why not a domino?
5. Show the rest of `notch`. How many columns does the pair fill, and how many ways can it lie?
6. Could an L cover only one cell of the leftmost column?
7. Try to list all the tilings of a strip 3 columns wide, sorted by start. Then show `starts` and compare.
8. How many tilings does an empty strip have, and why isn't it zero?
9. So what is the sum for any width? Show `counts`, then step through it. Which earlier total does each share come from?
10. How large can one sum get when every earlier count is just under the modulus?
11. Suppose there were no squares, but a domino could lie flat. How many tilings would a strip 4 columns wide have, and which ones are new? Show `flat-domino`.

## Traps

- **Letting a domino lie flat.** Ask: "What could sit between the two L pieces?" Let them run `four-columns`: twice the last count plus the one three back gives 11, not 9.
- **Forgetting the square.** Ask which piece fills two whole columns. Let them run `example-1`: it gives 1, not 2.
- **Counting an L pair once.** Ask them to turn the pair upside down. Let them run `example-2`: it gives 4, not 5.
- **Starting an empty strip at zero.** Ask what is left after a domino on a strip 1 column wide. Let them run `one-column`: it gives 0, not 1.
- **A 32-bit sum.** Ask what a signed 32-bit integer does with a sum near 4 billion. Let them run `forty-columns`.
- **Taking the remainder only at the end.** Ask how fast the counts grow. Let them run `hundred-columns`, where a signed 64-bit integer has already overflowed.
- **Plain recursion, with nothing stored.** Ask how often the same width is counted again. Let them run `forty-columns`, which never finishes in time.

## Prerequisites

- A list that is filled in from left to right, each entry from earlier ones.
- Taking a remainder after each step to keep numbers small.
- Checking small cases by hand before trusting a formula.
