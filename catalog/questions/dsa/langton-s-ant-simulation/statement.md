An ant walks over an `N` by `N` grid of 0s and 1s, given as `mat`. `N` is the number of rows, which is also the number of columns. Row 0 is the top row and column 0 is the leftmost column. The ant starts on the cell at `start_row` and `start_col`. At the start it faces east, toward larger column numbers. South is toward larger row numbers.

Each move goes like this. The ant reads the value of the cell it is standing on. If the value is 1, it turns 90 degrees to the right. If the value is 0, it turns 90 degrees to the left. Then it steps one cell forward in the direction it now faces. The cell it just left is flipped: a 0 becomes 1 and a 1 becomes 0.

Make `moves` moves, then return the ant's final position as [row, column]. If the ant steps outside the grid at any point, stop and return [-1, -1].

## Constraints

- `1 <= N <= 200`, and every row of `mat` has `N` values
- Each value in `mat` is 0 or 1
- `0 <= start_row < N` and `0 <= start_col < N`
- `0 <= moves <= 100000`
