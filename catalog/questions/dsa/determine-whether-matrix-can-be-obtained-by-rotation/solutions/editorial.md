## Turn and compare, up to four times

A clockwise quarter turn has a fixed rule. The cell at row i, column j moves to the cell at row j, column n - 1 - i. Written the other way round: the new grid at row i, column j holds what the old grid had at row n - 1 - j, column i.

Only four results are possible. Zero turns, one, two and three. A fourth turn gives back the start. So check each result against target in turn, and return true as soon as one matches. If none does, return false.

Take mat = [[0, 0], [1, 1]] and target = [[1, 0], [1, 0]]:

| Turns | Grid | Equals target? |
|---|---|---|
| 0 | [[0, 0], [1, 1]] | no |
| 1 | [[1, 0], [1, 0]] | yes |

The match comes at one turn, so the answer is true.

Each turn copies the whole grid, which is n × n cells, and there are at most four turns. So the time is O(n²) and the extra space is O(n²) for the copies. A grid can also be turned in place, but for n up to 10 the copies are simpler and just as fast.
