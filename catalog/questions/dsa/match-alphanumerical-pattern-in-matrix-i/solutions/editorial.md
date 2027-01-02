## Compare every two cells

Finding a fixed word in a grid is easy: compare each cell. Here a letter has no value of its own, so one cell often can't say whether it is right.

Start with where the block can go. Its top-left corner fixes the whole block, and the block must stay inside the matrix. So try every possible corner, row by row, and return the first one that fits.

Now check one block against the rules, word for word. A fixed digit must be equal. Two cells with the same letter must hold the same digit. Two cells with different letters must hold different digits.

The picture below tries the four corners of the last example. Watch which cells turn red at each corner.

<figure data-figure="cell-pairs"></figure>

This is correct, because every rule is about one cell or two cells, and we check them all. It is also slow. A pattern of 25 by 25 letters has almost 195,000 pairs of cells. A 50 by 50 matrix gives it 676 corners, so a bad case compares over 130 million pairs.

With an R by C matrix and an r by c pattern, that is O(R · C · (r · c)²) time. It needs O(1) extra space.

## Write down each letter's digit

When we reach a cell, the earlier cells tell us only two things. Which digit does this letter already have? Which letter already owns this digit? So write those answers down instead of reading the cells again.

Keep two small tables for each block. One goes from letter to digit, the other from digit back to letter. Each letter cell needs one lookup in each:

- The letter has a digit: this cell must hold the same one.
- The letter is new, but its digit belongs to another letter: the block fails.
- Both are new: write the pair in both tables.

A fixed digit skips the tables and is only compared. The picture below runs this on the same four corners, one cell at a time.

<figure data-figure="two-tables"></figure>

### Why both tables

The first corner shows it. The block starts 4 4 under the letters a and b. The letter b is new, so the first table has nothing against it. Only the second table knows that 4 already belongs to a.

With the first table alone, the matrix `[[4, 4, 1]]` and the pattern `ab` would return `[0, 0]`. The right answer is `[0, 1]`.

### Two more traps

Start both tables empty at every corner. A letter's digit belongs to one block. Carried over to the next, it rejects blocks that fit.

Don't put the pattern's fixed digits in the tables. In the matching block, b stands for 3 while the pattern also has a fixed 3. That is allowed.

### Cost

There are at most R · C corners, and each reads at most r · c cells with constant work. That is O(R · C · r · c) time. The bad case above now reads 422,500 cells at most.

The tables hold at most 10 digits and 10 letters, since each letter in them owns a different digit. So the extra space is O(1).
