## Scan, and flood each island once

Walk the cells row by row. Most cells are water or land already counted, so you skip them. When you find land you have not visited, that cell is the first cell of a new island. Count it, then visit every land cell you can reach from it by moving up, down, left or right. Mark each cell as you reach it, so the scan never counts the same island again.

Visiting the island uses a stack instead of recursion. An island can have tens of thousands of cells, and a recursive call for each one could run out of room.

Every island is counted exactly once, at its first cell. This takes O(m × n) time for an m × n map, since each cell is looked at a few times. Space is O(m × n) in the worst case, for the visited marks and the stack.

## A walk-through

Take the map

```
0 1 0
1 1 1
0 1 0
```

The scan reaches the top middle cell first. It is land, so the count goes to 1. The flood then reaches the three cells in the middle row and the bottom middle cell, and marks them. The rest of the scan finds only water and cells already marked. The answer is 1.
