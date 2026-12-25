## Count the capitals

A word can mix capitals and lower-case letters in many ways, and only three shapes are right. We could write a separate check for each shape. That works, but it reads the word up to three times.

One number does most of that work: how many capitals the word has. A word of five letters has from 0 to 5 of them.

- **0** fits: no letter is a capital.
- **5** fits: every letter is a capital.
- **1** may fit, if that capital is the first letter.
- **2, 3 or 4** fit nothing. That is too many for one capital at the front, and too few for every letter.

So read the word once and count its capitals. The picture below does this on `tOKYO`. Under the word is a cell for each number of capitals it could have. A capital rules out the lowest number left, and a lower-case letter rules out the highest. Watch which one is still there at the end.

<figure data-figure="no-shape"></figure>

The code keeps only the count, not the crossed-out numbers. They show why the count is enough: when the letters run out, one number is left, and its note gives the answer.

### When the count is one

Here the count alone can't decide. `Paris` has one capital, at the front, so it's right.

<figure data-figure="front-capital"></figure>

The next word, `xYz`, also has one capital, but it sits in the middle.

<figure data-figure="inside-capital"></figure>

Both walks end on 1. The difference is the first letter, so the code looks at it once more. If there is one capital and the first letter is a capital, they are the same letter.

This is the check people forget. Code that accepts any word with at most one capital returns true for `xYz`, the test `lone-capital-inside`.

### When every letter is a capital

The number to compare with is the length of the word, not a fixed number. `NYC` has three capitals and three letters.

<figure data-figure="every-capital"></figure>

A word of one letter is always right. `q` has no capitals, and `Q` has as many capitals as letters.

### Why it's correct

Every count is covered. Zero means no letter is a capital, and a count equal to the length means they all are. If the count is one, the first letter settles it. Any other count leaves at least two capitals and at least one lower-case letter, and no shape allows both.

### Cost

The loop reads each of the `n` letters once, with constant work for each, so it takes O(n) time. Only the count is kept, so it takes O(1) space.
