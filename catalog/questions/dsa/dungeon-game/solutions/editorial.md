## Try every route

Walk every route from the top-left room to the bottom-right room, moving right or down. Along one route, the running total of room values gives the health at each step. The hero needs a starting health high enough that his health never drops below 1, so the start must be at least `1 - lowest running total`, and at least 1.

Trying every route gives the right answer, but the number of routes grows very fast. On a 200 by 200 grid it is far too many to check one by one.

## Work backwards from the bottom-right room

Think about what each room needs. Let `need[i][j]` be the least health the hero can have on arriving at room `(i, j)` and still reach the end alive. The bottom-right room needs `1 - value` if the value is negative, and at least 1 in every case.

For any other room, the hero leaves it to the right or down, and he should take whichever of those two rooms needs less. So the room needs `min(need of right, need of down) - value`, but never less than 1.

The answer is `need[0][0]`. Fill the table from the bottom-right corner back to the top-left, so each room uses rooms that are already done.

On the first example, `dungeon = [[1, -3, 3], [0, -2, 0], [-3, -3, -3]]`, the table is:

| Row | Column 0 | Column 1 | Column 2 |
|---|---|---|---|
| 0 | 3 | 4 | 1 |
| 1 | 6 | 6 | 4 |
| 2 | 10 | 7 | 4 |

The bottom-right room is 4, since `1 + 3 = 4`. The top-right room needs `max(1, 4 - 3) = 1`. The top-middle room sees the right room needing 1 and the room below needing 6, so it takes 1 and needs `max(1, 1 + 3) = 4`. The top-left room takes the smaller of 6 and 4, which is 4, and needs `max(1, 4 - 1) = 3`. The answer is 3.

Filling the table takes O(rows × columns) time and space.
