## Copy each cell to its flipped position

The copying is short. What goes wrong is the shape: a grid that isn't square changes its shape when you flip it, so the answer can't be the same size as the original.

Start with one cell. The value at row 0, column 2 of `matrix` belongs at row 2, column 0 of the answer. The row number and the column number trade places, and nothing else changes.

That one rule also gives the size. Column numbers become row numbers, so `n` columns become `n` rows. In the same way, `m` rows become `m` columns. So make a new grid with `n` rows and `m` columns first, then copy every cell into it: `result[j][i] = matrix[i][j]`.

The picture below runs this on the fourth example, a grid with 2 rows and 3 columns. Watch the shading: as the code moves along one row of the original, it moves down one column of the answer.

<figure data-figure="copy"></figure>

### Why it's correct

Two different cells can't land in the same place. Trading a place's two numbers back gives just one cell, and only that cell lands there. So no value is overwritten.

The new grid has exactly as many cells as the original, so every one of them gets a value. A cell whose two numbers are equal, such as row 1, column 1, needs no special case. The same line of code copies it.

### The trap

It is easy to get the size of the answer wrong. The code below makes only as many rows as the smaller side. A square grid hides the mistake, because its sides are equal.

<figure data-figure="too-few-rows"></figure>

The test `wide-trap` catches it: a grid with 4 columns needs 4 rows, and this code returns 2. A tall grid breaks a different version. If the code uses the row count for both sides, it reads past the end of a row, and `tall-trap` shows it.

### Cost

Each of the `m × n` cells is copied once, so the time is O(m × n). You can't do better, since every value must be written. The new grid holds `m × n` values, so the space is O(m × n). Beyond the answer itself, the code keeps only a few numbers.
