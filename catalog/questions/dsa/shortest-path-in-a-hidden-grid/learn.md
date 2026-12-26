## Pattern

Map a hidden area with steps you can undo, then run a breadth-first search on the map to find the fewest moves.

## Key insight

Exploring doesn't count, and every move can be undone, so we can map every cell we can reach before choosing a route. On the map, take cells in the order they got their numbers. Nearer cells are then always taken first, so the first number a cell gets is its fewest moves.

## Questions that lead there

1. Show `question`. You can see the walls here. What can your code find out from where it stands?
2. How does it learn about a cell two moves away?
3. You moved into a cell and none of its sides is new. How do you get to the sides you haven't tried?
4. Show `map`, then step through it. Before each step, ask which side it tries next.
5. The walk reaches the target after 5 moves. Is 5 the answer? What do the two cells beyond the target change?
6. Now you have a map. Which cell's number do you know at once? Which cells can you number next?
7. Show `measure`, then step through it. Before each step, ask which cell is taken and which cells get a number.
8. Why can't a shorter route into a cell turn up after it has its number?
9. Why not search in this order on the hidden grid itself? What would it cost to get from one waiting cell to the next?

## Traps

- **Returning the first route found.** Ask: "What chose that route, its length or the order of your directions?" Let them run `dfs-trap`, then show the picture first-route and step through it.
- **Counting rows and columns to the target.** Ask: "What if a wall is in the way?" Let them run `maze-detour`.
- **Ending the walk at the target.** Ask: "Is every cell of the shortest route on your map yet?" Let them run `random-large`.
- **Forgetting to step back.** Ask: "Where does the master think you are now?" Let them run `random-small-1`.
- **Moving into cells that are on the map already.** Ask: "How many calls does each cell cost you?" Let them run `open-large`.
- **Not checking the start.** Ask: "What if you begin on the target?" Let them run `single-cell`.
- **No answer for a target nobody can reach.** Ask: "What if the walk ends and isTarget never said yes?" Let them run `example-3`.

## Prerequisites

- Depth-first search on a grid, with a stack.
- Breadth-first search with a queue.
- A set or a map keyed by row and column.
