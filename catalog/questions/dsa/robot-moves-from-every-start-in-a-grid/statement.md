A robot stands on an `n` by `n` grid. The top-left cell is row 0, column 0, and the bottom-right cell is row `n - 1`, column `n - 1`. The robot starts at `start_pos`, given as `[row, col]`.

You get a string `s` of moves. Each letter is one move: `L` goes left, `R` goes right, `U` goes up and `D` goes down.

For each index `i` of `s`, the robot begins at `start_pos` and carries out the moves from index `i` to the end of `s`, one at a time. It stops as soon as the next move would take it off the grid. Count how many moves it carries out.

<figure data-figure="question"></figure>

Return a list with one count for each index of `s`, in order.

## Constraints

- `1 <= n <= 500`
- `1 <= s.length <= 500`
- `start_pos` has two values, `0 <= start_pos[0] < n` and `0 <= start_pos[1] < n`
- `s` contains only the letters `L`, `R`, `U` and `D`
