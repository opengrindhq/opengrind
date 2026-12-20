## Search from every cell

Rain can split at every cell and run many ways, and any one of them might reach an ocean. So a cell's answer depends on every path down from it, not on one.

The plain way follows them all. Take each cell in turn. Search from it, moving to any side neighbour that is not higher, and collect every cell the search reaches. If those cells touch the top or left edge and the bottom or right edge, the start cell counts.

The picture below runs this on the first example, one start cell at each step. Rows and columns count from zero.

<figure data-figure="every-cell"></figure>

Watch row 1, column 0, the 3. Its lowest neighbour is the 1 above it, which goes nowhere but the top edge. The rain also runs right, into the 2, and on down to the bottom edge. Following only the lowest neighbour would miss that and leave the 3 out. Every downhill path counts.

This is correct, but slow. Each search starts from nothing, and the searches walk the same cells again and again. With m rows and n columns there are m × n searches, and one can reach every cell. The time is O(m²n²): on a 200 by 200 island, about 1.6 billion cell visits. The space is O(mn), for one search's cells and stack at a time.

## Flood inward from both oceans

Turn the question round. Rain runs down from a cell to the sea. So climb up from the sea instead: start at an ocean's edge and move only to neighbours that are not lower. Every cell this climb reaches has a downhill path to that ocean, the climb's path in reverse.

Do it once for each ocean. The Pacific flood starts from the top row and the left column. Keep the edge cells on a stack. Take one off, and add each side neighbour that the flood doesn't hold yet and that is at least as high. When the stack is empty, the flood holds every cell that drains to the Pacific. Then do the same from the bottom row and the right column for the Atlantic. The cells in both floods are the answer.

The picture below runs both floods on the first example. Each step takes one cell off the stack.

<figure data-figure="flood"></figure>

Watch the level steps. From the 2 at row 0, column 1, the Pacific flood takes in the 2 below it. A level neighbour counts: rain runs across flat ground. Watch row 1, column 2 too. The 4 sits on the right edge, yet the Pacific flood climbs to it from the 2 above it: its rain can run down that way to the top edge.

Why is nothing missed? Take any cell whose rain reaches the Pacific. Walk its downhill path backwards from the edge cell where it ends. Each step of that walk goes to a cell at least as high, so the flood takes the same step. And the flood takes no other step, so it never adds a cell that can't drain there.

One near-miss breaks it: climbing only into strictly higher neighbours. Test `equal-step-trap` has a 9 in the top-left corner with another 9 below it. Rain runs across from one to the other, then down to the bottom edge. A strict climb from the bottom reaches the 9 in the middle row, then stops, and leaves the corner out.

Each flood puts a cell on the stack at most once, because a cell is added to the flood when it goes on and is never added again. Each cell then checks four neighbours. So the time is O(mn) for each flood, and O(mn) in all. The space is O(mn) for the two floods and the stack.
