## Pick the best type each time

Look at every type that still has boxes left, and pick the one with the most units per box. Load as many of its boxes as still fit, drop that type, and repeat until the truck is full or the types run out.

This is correct: the best type left is always the right one to take next. Each round scans the remaining types, so the work is O(k × k) time for k types, and O(k) space for the list of types.

## Sort by units per box

Every box takes the same room in the truck. So a box with more units is never worse than one with fewer. Sort the types by units per box, highest first, and load in that order.

On the first example, `box_types = [[4, 2], [2, 6], [5, 3]]` and `truck_size = 7`, the order is 6 units, then 3 units, then 2 units:

| Type | Units per box | Boxes in stock | Boxes loaded | Room left | Units added |
|---|---|---|---|---|---|
| 2 boxes of 6 units | 6 | 2 | 2 | 5 | 12 |
| 5 boxes of 3 units | 3 | 5 | 5 | 0 | 15 |
| 4 boxes of 2 units | 2 | 4 | 0 | 0 | 0 |

The total is 12 + 15 = 27. Sorting takes O(k log k) time, and loading is one pass over the sorted types: O(k log k) time, O(k) space.
