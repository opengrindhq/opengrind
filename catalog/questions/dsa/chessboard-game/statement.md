Picture a grid of squares with 15 columns and 15 rows. Label each square (x, y), where x and y each run from 1 to 15.

A counter starts on one square. Two players take turns, and the player who moves first is called First. On a turn, the counter moves to one of four squares relative to where it is now: change x by -2 and y by +1, or change x by -2 and y by -1, or change x by +1 and y by -2, or change x by -1 and y by -2. A move is legal only if the target square is still on the grid. A player who has no legal move loses.

You receive two lists, xs and ys. Square i is (xs[i], ys[i]). Every square starts its own separate game, and First always moves first in each. For each square, return "First" if the player moving first can force a win, and "Second" if not. Return the answers in the same order as the input.

## Constraints

- `1 <= len(xs) <= 5000`
- `len(ys)` equals `len(xs)`
- `1 <= xs[i] <= 15` and `1 <= ys[i] <= 15` for every `i`