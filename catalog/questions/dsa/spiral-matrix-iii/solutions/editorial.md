## Walk the spiral leg by leg

Start the answer with the given cell. Then walk the spiral: one step east, one step south, two steps west, two steps north, three steps east, and so on. The turns go east, south, west, north, and each pair of legs is one step longer than the pair before it.

Every step lands on some cell, but only the cells inside the grid are kept. A step outside the grid still counts as a step, so the walk keeps going until the answer holds `rows × cols` cells. Then it stops at once.

On the first example, `rows = 3`, `cols = 3`, start at the centre `[1, 1]`. The walk goes east to `[1, 2]`, south to `[2, 2]`, west two steps to `[2, 1]` and `[2, 0]`, north two steps to `[1, 0]` and `[0, 0]`, then east: `[0, 1]`, then `[0, 2]`. That is the ninth cell, so the walk stops.

Complexity: the legs keep growing, so each square of cells around the start is covered in about as many steps as its side squared. Every cell lies within `max(rows, cols)` steps of the start, so the walk takes O(max(rows, cols)²) steps. The answer itself takes O(rows × cols) space.
