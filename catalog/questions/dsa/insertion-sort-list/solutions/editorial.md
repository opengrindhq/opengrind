## Splice each node into the ordered part

Keep the nodes already in order in a run that starts empty. A dummy node sits in front of the run, so there is always a node before its first real node.

Take the next node from the input. Walk the run from the dummy node while the following node is smaller than the new one. Then link the new node in front of the node where the walk stopped. Save the input's next node before moving anything, so the rest of the input is not lost. An equal value stops the walk too, so the new node lands in front of an equal one. Equal values look the same, so the output is the same either way.

Walk through `[7, 3, 9, 1]`:

| Node | Walk stops before | Run after the splice |
|---|---|---|
| 7 | (run is empty) | 7 |
| 3 | 7 | 3, 7 |
| 9 | (end of run) | 3, 7, 9 |
| 1 | 3 | 1, 3, 7, 9 |

Each node may walk the whole run. For a list in reverse order every node walks to the end, so the time is O(n²) in the worst case. The extra space is a dummy node and a few pointers: O(1).
