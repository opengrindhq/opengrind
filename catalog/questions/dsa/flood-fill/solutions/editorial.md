## Sweep the grid until nothing changes

Mark the starting cell as inside the region. Then scan every cell. A cell with the old colour that touches a marked cell joins the region. Keep scanning until a full scan adds nothing, then recolour the marked cells. Each scan spreads the region by at least one step, so a winding region can need many scans: O(m·n·p) time, where p is the number of scans.

## Walk the region with a list of cells

Recolour the starting cell and put it on a list. Take the most recently added cell off the list. Each of its four neighbours that still has the old colour gets recoloured and goes on the list. When the list is empty, the region is done.

Every cell is recoloured once and added once, so the work is proportional to the size of the region: O(m·n) time and O(m·n) space in the worst case. The list lives on the heap, so a long winding region does not run into a call-stack limit.

On the first example, `image = [[0, 1, 0], [1, 1, 1], [0, 1, 0]]`, start `(1, 0)`, new colour 5:

| Cell taken off the list | Neighbours recoloured | List afterwards |
|---|---|---|
| (1, 0) | (1, 1) | (1, 1) |
| (1, 1) | (0, 1), (2, 1), (1, 2) | (0, 1), (2, 1), (1, 2) |
| (1, 2) | none | (0, 1), (2, 1) |
| (2, 1) | none | (0, 1) |
| (0, 1) | none | empty |

The five 1s become 5, and the 0s stay.
