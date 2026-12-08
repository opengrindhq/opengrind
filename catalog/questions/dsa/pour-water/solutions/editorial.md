Each unit of water is dropped on its own, so the answer is found by simulating the units one after another. The only question for each unit is which column it settles in.

## Unit by unit

Keep a level for every column, starting from the ground heights. For one unit, walk left from column `k` as long as the next column is not higher than the current one. Remember the lowest column met on the way, taking the first one reached when several are equal. Do the same walk to the right. If the lowest column on the left is lower than column `k`, the unit goes there. Otherwise, if the lowest column on the right is lower than column `k`, the unit goes there. Otherwise it stays in column `k`. Add one to the level of the chosen column and move on to the next unit.

Time is O(volume * n), since each unit does two walks of at most n columns. Space is O(n) for the levels.

Walk-through with heights `[3, 1, 2, 5]`, volume 3, and `k` = 1. The first unit finds no lower side, so column 1 becomes 2. The second finds none either, and column 1 becomes 3. The third finds column 2 at level 2, lower than column 1 at 3, on the right, so it falls there and column 2 becomes 3. The result is `[3, 3, 3, 5]`.

Two bugs to avoid: checking the right side first, and comparing ground heights while forgetting the water already placed.
