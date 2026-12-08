## Take each level as a batch

Keep a queue that starts with the root. Each pass through the loop handles one whole level: the queue holds exactly the nodes of that level at the start of the pass. Add up their values, divide by how many there are, and put their children into the queue for the next pass.

Every node is queued once and handled once, so time is O(n). The queue never holds more than one level plus the next, so the extra space is O(w), where w is the widest level. Sum the values in a wide type, since a level of large 32-bit values can pass the 32-bit range.

Walk through `[8, 4, 10, 1]`:

| Pass | Queue at the start | Level total | Count | Average | Queued for next pass |
|---|---|---|---|---|---|
| 1 | 8 | 8 | 1 | 8 | 4, 10 |
| 2 | 4, 10 | 14 | 2 | 7 | 1 |
| 3 | 1 | 1 | 1 | 1 | none |

The result is `[8, 7, 1]`.

A depth-first walk that keeps a total and a count for each depth also works. It needs extra space for the recursion, up to the tree's height.
