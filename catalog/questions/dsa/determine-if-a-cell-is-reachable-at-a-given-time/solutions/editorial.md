## Track every reachable cell

Keep the set of cells the walker can stand on after each second. Start with the start cell. For each second, replace the set with every cell next to a cell already in it, never the cell itself. After t seconds, check whether the target is in the set. This is exact, but the set holds up to (2s + 1)^2 cells after s seconds, so the total work grows with t cubed. It only works for small t, and it is O(t^3) time and O(t^2) space.

## Compare with the longer gap

Let dx and dy be the horizontal and vertical gaps. A diagonal step closes one unit of each gap at once, so the walker needs at least max(dx, dy) seconds. Any longer time also works, because the extra seconds can go on moves that cancel out. The one exception is a walker that starts on its target: it must move every second, so it can't spend exactly one second. Zero seconds leaves it where it is, which is allowed. This takes O(1) time and O(1) space.

Walkthrough on example 1, start (1, 1), target (4, 2), t = 3. The gaps are dx = 3 and dy = 1, so the longer gap is 3. Since t = 3 is at least 3, the answer is true. The walker goes diagonally to (2, 2), then right to (3, 2) and (4, 2).
