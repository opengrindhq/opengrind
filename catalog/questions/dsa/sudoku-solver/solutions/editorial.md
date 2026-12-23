## Fill blanks in reading order

A digit can fit its blank today and leave another blank with nothing later. So we can't always tell which digit is right by looking at one cell.

We can tell which digits are wrong. A blank can't hold a digit that is already in its row, its column or its box. The picture below works this out for one blank of the fourth example.

<figure data-figure="one-blank"></figure>

The box matters as much as the other two. Checking only the row and the column would allow a 7 here. The test `example-4` catches that mistake: the grid comes back full, with digits repeated in some boxes.

Now go through the blanks from top left to bottom right. Write the first digit that fits and move to the next blank. If some blank has no digit that fits, an earlier choice was wrong. Go back to the blank before and try its next digit. If it has none, clear it and go back again.

The picture below runs this on the fourth example. Watch the first blank. Both 6 and 7 fit it, and 6 is tried first. Two blanks later, nothing fits.

<figure data-figure="reading-order"></figure>

This is called backtracking: make a choice, go on, and undo it when it leads nowhere.

### Why it finds the answer

A digit is skipped only when its row, column or box already has it, or when every way to go on from it has failed. So the true digit is never skipped for good. The puzzle has one solution, so the first full grid is the answer.

Going back is not optional. The test `dead-end-trap` fails code that keeps the first digit that fits: some blanks stay empty. Clearing matters too. A failed digit left on the board would still block its row, column and box.

### Cost

With `m` blanks and up to 9 digits for each, the worst case is O(9^m) time. The checks cut most of that away. The list of blanks and the calls in progress take O(m) space.

## Fill the blank with fewest options first

Reading order guessed at the first blank, although other blanks on that board had only one digit that fit. A blank like that needs no guess.

So before each write, count the digits that fit every open blank, and fill the one with the lowest count. The picture below runs this on the same board. Watch the first blank, row 4, column 0. Its count starts at 2 and falls to 1 before we reach it.

<figure data-figure="fewest-first"></figure>

Seven blanks took seven writes, and nothing was taken back. Reading order needed eleven steps for the same grid.

Harder puzzles can reach a point where the lowest count is 2 or more. Then we do guess, and go back if it fails, exactly as before. The guess is between fewer digits, so there are fewer branches to try. And a blank whose count is 0 is picked at once, so a dead end is found right after it appears.

The order of the blanks never changes the answer, because every blank must be filled in the end.

### Count the options quickly

Counting for every blank at every step would be slow if each count read a whole row, column and box. Instead, keep one number for each row, column and box, used as a set of bits. Bit 5 is on when a 5 is already there. The digits that fit a blank are the bits that are off in all three of its numbers.

Taking a digit back must turn its bit off in all three. Miss one, and a digit that is gone still blocks other blanks.

### Cost

Each call counts the digits for every open blank, so the worst case is O(m × 9^m) time. But on real puzzles few guesses are left. The open blanks and the calls in progress take O(m) space. The 27 bit sets are a fixed size.
