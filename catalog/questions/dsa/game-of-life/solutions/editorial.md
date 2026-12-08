## Read from a copy

Every cell's next state depends on its eight neighbours' current states. If you change the board as you go, a cell you already updated would feed a wrong count into a later cell. So copy the board first, count every cell from the copy, and write each result into the original. The copy keeps every update simultaneous. The time is O(mn), because each cell looks at eight neighbours, and the extra space is O(mn) for the copy.

## Next state in a spare bit

Each cell holds only 0 or 1, so a number has room for a second bit. Count neighbours using the first bit, which still holds the old state for every cell. Write each cell's next state into the second bit by adding 2 when the cell lives on. Once every cell is done, shift the whole board right by one bit, which drops the old state and leaves the new one. This is still O(mn) time, and it uses O(1) extra space.

Take the first example, the vertical bar `[[0, 1, 0], [0, 1, 0], [0, 1, 0]]`. The middle cell has two live neighbours, so it lives on and becomes 3 (its old bit 1 plus the new bit 2). Each end cell has one neighbour and becomes 0. The empty cell at row 1, column 0 sees three live neighbours and becomes 2. After the shift, the board is `[[0, 0, 0], [1, 1, 1], [0, 0, 0]]`, the bar lying flat.
