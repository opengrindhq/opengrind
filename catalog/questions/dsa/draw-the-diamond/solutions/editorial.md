## Draw the outline, then fill it

You see four slanted lines and a filled shape. The code has to return rows of text. The hard part is turning one into the other, for every cell, without being one column off.

The first idea follows the eye. Start with a page full of `e`. In each cell, write the two slashes of every line, then put `o` in the gap between them.

Line `k` of the upper half has its slashes at columns `s - 1 - k` and `s + k` of the cell. They start side by side and move apart. Line `k` of the lower half has them at `k` and `2 * s - 1 - k`, moving back in. A cell in the middle of the page also adds its own top row and left column.

The picture below draws one cell of size 3. Watch the orange parts: each step writes one line of the upper half and one of the lower half.

<figure data-figure="outline"></figure>

It is correct, and it writes each character at most twice. A case has `r × c` cells of `4s²` characters, so it takes O(r × c × s²) time and the same space.

Speed is not its weakness. It needs four formulas for the slashes, and each can be off by one. It also keeps the whole page in memory, because a cell touches many lines.

## Work out each character from its distance to the cell middle

The border has one property that replaces all four formulas. Follow an edge of the diamond: one step down always comes with one step sideways. One distance grows by 1 and the other shrinks by 1, so their sum never changes.

That sum is `d = dy + dx`. On the whole border it is `s - 1`. The picture below shows it for one cell of size 3, where the border is at 2.

<figure data-figure="totals"></figure>

So a character needs nothing but its own place in its cell. Compare `d` with `s - 1` to get `o`, border or `e`. On the border, the quarter picks the slash: `/` when the character is upper and left, or lower and right, and `\` otherwise.

Now the picture can be built in the order it is returned, line by line. For each line, go through the `c` cells, and through the `2 * s` columns of each. The column restarts at 0 in every cell, so every cell gets the same piece.

The picture below builds the same cell. Watch `dy` at the start of each line: it says how much is left for `dx` before the border is reached.

<figure data-figure="row-by-row"></figure>

### Why it is correct

Each character is decided by the rule in the statement, from its own `dy` and `dx`. No character depends on another one. The loops visit each cell row, each line in it, each cell and each column once, in the order the lines are read.

Size 1 needs no special case. The border is then at `d = 0`, and all four characters have `d = 0`. They are all slashes, as `min-cell` checks.

### The trap: swapping the two counts

`r` counts rows of cells going down, and `c` counts cells across. Swap them and each diamond still looks right. The picture below runs that mistake on three rows of two cells.

<figure data-figure="swapped"></figure>

When `r` equals `c`, the two pictures are the same. So `example-1` passes with this mistake, and `tall-strip` catches it.

### Cost

Each character takes a fixed amount of work, so a case takes O(r × c × s²) time. That is the size of the picture, and no answer can write it in less. The lines returned take O(r × c × s²) space. Beside them, only the line being built is kept.
