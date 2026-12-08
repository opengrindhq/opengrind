## Try every move sequence

Walk the moves recursively. From each cell, try the four moves. A move that leaves the grid ends that path, so it counts once. A move that stays on the grid continues the walk with one fewer move left. Add up all the exits. It is correct, because each path is counted exactly once, at the move that takes the ball off. But every cell branches four ways at each step, so the work is O(4^max_move), which grows far too fast for the larger values of max_move.

## Count the paths on each cell after each move

Keep a table with how many paths are still on the grid and standing on each cell. Start with 1 on the starting cell. For each move, pass every count to the four neighbours. A neighbour that is off the grid takes no count; instead, the count is added to the answer, because those paths end on that move. Take the answer modulo 10^9 + 7 as you go.

Take the second example, a 2 by 3 grid with `max_move` 1, starting at the top right cell. The table starts with 1 on that cell. Moving up or right takes the ball off the grid, so 1 + 1 = 2 is added to the answer. Moving down or left lands on a cell inside the grid, which the loop has no more moves to use. The answer is 2.

Each move visits every cell once and tries four directions, so the work is O(max_move * m * n) time and O(m * n) space. With the limits at 50, that is about half a million steps.
