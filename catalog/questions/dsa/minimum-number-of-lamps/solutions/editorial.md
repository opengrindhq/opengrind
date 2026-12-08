## Light what the lamps miss

The given lamps light their own cells and the cells beside them. Mark those first. Some cells are still dark.

Scan from the left and stop at the first dark cell. Every cell before it is already lit, so only the cells from here rightwards matter. That dark cell must be lit by a lamp on itself or on one of its free neighbours. Pick the one furthest right: if the cell to the right is free, use it, otherwise use the dark cell itself. Such a lamp covers the dark cell and reaches at least as far right as any other choice, so it can't leave anything worse behind.

Mark what the new lamp lights, then keep scanning. Each dark cell costs one lamp, and every choice is safe, so the count is the answer.

Walkthrough on `*...`, a row of four cells. The lamp at 0 lights cells 0 and 1. Cell 2 is the first dark cell. Its free neighbours are cells 1, 2 and 3, and cell 3 is the furthest right. A lamp there lights cells 2 and 3, and the whole row is lit.

| Step | First dark cell | Free neighbours | Lamp placed | Extra lamps |
|---|---|---|---|---|
| 1 | cell 2 | cells 1, 2, 3 | cell 3 | 1 |

Complexity: O(n) time to mark the lit cells and scan once, and O(n) space for the marks. Trying every set of extra lamps is exponential, so that approach only suits checking very small rows.
