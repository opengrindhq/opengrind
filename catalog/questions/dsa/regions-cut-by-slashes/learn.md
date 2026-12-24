## Pattern

Union-find over the pieces of a grid. Cut each cell into four triangles, join the ones that touch, and count the groups left.

## Key insight

A line only ever runs along a diagonal of its cell. So cut every cell along both diagonals, and no line runs through a triangle. A region is then a group of triangles linked by touching pairs with no line between them.

## Questions that lead there

1. Show `question`. How many regions are there, and which one spreads over several cells?
2. Count the pieces inside each cell and add them up. What do you get for this square, and why is it too many?
3. You know how to flood an island on a grid of squares. What stops you from flooding these cells directly?
4. What if you look closer, at small squares inside each cell? Show `blow-up`, then step through it.
5. How do you count the regions now? Show `flood`, then step through it.
6. Would two by two small squares for each cell be enough? Draw two slashes side by side and check.
7. A line always runs along a diagonal. What is the smallest set of pieces that no line ever runs through? Show `pieces` up to the cut cells.
8. Which triangles does a slash leave joined? A backslash? A blank cell? Now show the joined triangles.
9. Which triangles touch across the border between two cells? Can a line ever keep them apart?
10. Start with every triangle as a group of its own. What happens to the number of groups when two of them join? Show `links`, then step through it.
11. In the last join on that picture, why does the count stay the same?

## Traps

- **Counting each cell on its own.** Ask whether open cells side by side are one region or several. Let them run `blank-pair`.
- **Joining across the top and bottom borders only.** Ask whether a region can reach its neighbour through the side. Let them run `two-cols`.
- **Mixing up the two diagonals.** Ask which two sides a backslash leaves joined. Let them run `back-diagonal`.
- **Lowering the count for every join.** Ask what a join does when both triangles are already in one group. Let them run `blank-five`.
- **Two by two small squares for each cell.** Ask where the open squares between two slashes touch. Let them run `slash-row-then-blank`.

## Prerequisites

- Grids and walking between neighbouring cells.
- Flooding one island from one cell.
- Following parent links to a root.
