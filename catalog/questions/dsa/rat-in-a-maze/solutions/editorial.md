## Walk every route and undo each step

The grid is at most 5 by 5, so there are at most 25 cells. Trying every route is fast enough, and it is the right tool here. The answer is the list of all routes, so every route has to be found anyway.

Start at the top-left cell and mark it. Try the four moves in a fixed order. A move is allowed when the cell it reaches is open and not yet marked on this route. Step in, mark the cell, and add the move's letter to the route. When the rat reaches the bottom-right cell, save the route.

After each try, step back: remove the letter, and unmark the cell. This matters. A cell that was only part of a dead end must be free again for the next route. Without that step, one route can block the others.

Walk through `grid = [[1, 0], [1, 1]]`:

- Start at (0, 0), marked. Try down: (1, 0) is open, so step in and record `D`.
- From (1, 0), try right: (1, 1) is the bottom-right cell. Save `DR`.
- Step back to (0, 0), unmarking (1, 0).
- Try right from (0, 0): (0, 1) is blocked, so nothing is found.

The only route is `DR`. For `n` at most 5, the walk is cheap, and it returns every route with each route built once. Space is the marks plus the route being built, which is O(n*n).
