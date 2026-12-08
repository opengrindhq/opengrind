## Scan the row and column of each server

For each server, look along its whole row and its whole column for any other server. If one is found, the server counts. This is correct and easy to get right. At 250 by 250 it is still fast enough to pass, because each server needs at most about 500 cell reads. Its cost grows with the grid, though, so it is the version to mention first and then improve on.

## Count the servers in each line

A server has company exactly when its row holds more than one server, or its column does. So the work splits into two counts that do not depend on which server you look at.

First, count the servers in every row and in every column. Second, go through the grid again. Each server counts when its row total or its column total is more than one.

Take the grid `[[0, 1, 0], [0, 0, 0], [0, 1, 1]]`. The row totals are 1, 0 and 2. The column totals are 0, 2 and 1. The server at row 0, column 1 has column total 2, so it counts. The server at row 2, column 1 counts for the same reason. The server at row 2, column 2 has row total 2, so it counts too. The answer is 3.

Both passes touch each cell once, so the running time is O(m·n). The extra arrays hold one total per row and per column, so the space is O(m + n).
