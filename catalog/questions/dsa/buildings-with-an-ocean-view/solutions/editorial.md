## Check every building to the right

Take each building in turn. Look at every building after it, and keep the building only if all of them are strictly shorter. Each check is simple, and the answer is right.

But a long row with a falling skyline makes every building check all the buildings after it. With 100,000 buildings that is about five billion comparisons. Time is O(n^2), and space is O(n) for the answer.

## Scan from the right, keeping the tallest so far

Only the tallest building to the right of each position matters. So walk from the last building to the first, and keep the height of the tallest building seen so far, starting from 0.

A building has a view exactly when it is taller than that height. If it is, add its position to the answer and raise the height. Positions come out in reverse order, so reverse them at the end.

Take `[4, 2, 3, 1]`:

| Position | Height | Tallest to its right | View? |
|---|---|---|---|
| 3 | 1 | 0 | yes |
| 2 | 3 | 1 | yes |
| 1 | 2 | 3 | no |
| 0 | 4 | 3 | yes |

The collected positions are 3, 2, 0. Reversed, the answer is 0, 2, 3.

Each building is visited once, so time is O(n). The only extra memory is the answer, so space is O(n) for the output and O(1) besides.
