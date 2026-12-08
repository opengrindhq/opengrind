## Walk each island once

Scan every cell. When you reach land that has not been seen, start a walk from it. The walk marks the cell as seen, then takes cells off a stack and looks at their four neighbours. Any unseen land neighbour is marked and pushed onto the stack. When the stack is empty, the walk has covered one whole island, and the number of cells it visited is that island's area. Keep the largest area over the whole scan.

Take the grid `[[1, 1, 0, 0], [0, 1, 0, 1], [1, 0, 0, 1]]`. The scan meets land at the top left and starts a walk. It visits `(0,0)`, `(0,1)` and `(1,1)`, so the area is 3. Later the scan meets `(1,3)`, which walks `(1,3)` and `(2,3)` for an area of 2. The last island, `(2,0)`, has area 1. The largest is 3.

Every land cell is marked and pushed once, so the time is O(m·n). The seen table and the stack can each hold every cell, so the extra space is O(m·n).

A recursive walk would be shorter to write, but on a 50 by 50 grid of land it can go as deep as 2,500 calls. An explicit stack avoids that depth limit.
