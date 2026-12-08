## Make the moves one at a time

Follow the rule literally. Each move scans the array for the largest value and its leftmost place, scans again for the next value below it, and lowers that place. Repeat until the array is uniform, counting the moves.

This is correct, because the statement describes the process directly. But each move costs a full scan, and the number of moves can be close to n squared, so this is O(n * moves) time at the limits. Space is O(n).

## Sort, then count the levels below each value

Look at the moves from the value's side. A value only ever drops to the next distinct value below it. So a value needs one move for each distinct value beneath it, and no more. Repeats of a value are lowered together with the first one, so they add nothing of their own.

Sort the array. Walk through it once, keeping a level that goes up by one each time the value changes. Add the current level to the total for every value. Sorting costs O(n log n), and the walk costs O(n). Space is O(n) for the sorted copy.

On the second example, `[4, 9, 4, 6]`, the sorted array is 4, 4, 6, 9. The levels are 0, 0, 1, 2, so the total is 0 + 0 + 1 + 2 = 3. That matches the three moves in the example's own trace.
