## Fire first, then the person

Fire spreads one step each second, so a cell catches fire after as many seconds as the shortest walk from a burning cell to it. Those times don't depend on the person, so work them out first.

Checking every burning cell for each cell is correct but slow. It takes about `N * M * F` steps, where `F` is the number of burning cells, so it is O(N * M * F) time with O(N * M) space.

A better way is one breadth-first search that starts from every burning cell at once. Each cell gets its fire time the first time it is reached. That is O(N * M) time and O(N * M) space.

Then the person walks with a second breadth-first search. A cell may be entered at second `t` only if `t` is less than its fire time. Waiting never helps, because the fire only spreads, so the first time a cell is reached is its earliest arrival. The first escape cell taken off the queue is the answer, and an empty queue means -1. This search is also O(N * M) time and space.

## Walkthrough

Take example-1, a 5 by 5 grid with burning cells at row 1 column 3 and row 2 column 1. The person starts at row 2 column 2. Fire reaches row 1 column 2 and row 2 column 3 at second 1, row 3 column 2 and row 3 column 3 at second 2, and row 4 column 2 at second 3.

At second 1 the person can step down to row 3 column 2, which burns at second 2. The cell above, row 1 column 2, burns at second 1, so that way is closed. At second 2 the person steps to row 4 column 2. It burns at second 3, and it is an edge cell that is not a corner. The answer is 2.
