## Pattern

Topological sort on arrows you have to find yourself: each colour's smallest rectangle says which colours were printed after it.

## Key insight

A layer is a solid rectangle, so it covers at least the smallest rectangle round the cells of its colour. Any other colour that shows in there was printed later. The grid can be printed unless these arrows form a loop.

## Questions that lead there

1. Show `question`. Which colour was printed last? How can you tell?
2. Colour 4 shows in only two corners. What did its layer look like before anything was printed over it?
3. In general, what is the least a colour's layer must have covered?
4. Another colour shows inside that rectangle. Was it printed before or after? Show `arrows`, then step through it. Before each step, ask which arrows will be drawn.
5. Why does no arrow leave colour 3?
6. You have all the arrows. Which colour can go first, and what do you need to know about each colour to tell?
7. When you print a colour, which other colours could become free? Show `print`, then step through it. Before each step, ask which counts drop.
8. In `print`, colour 1 hides part of colour 2. Why is that fine?
9. What would the arrows look like in a grid that can't be printed? Show `stuck`, then step through it.
10. How does the code know, at the end, that some colours were stuck?

## Traps

- **Reading only the outline of each rectangle.** Ask: "Where could another colour sit without touching the edge?" Let them run `inner-ring-trap`, then show the picture of the outlines.
- **Counting the same arrow once for every cell.** Ask: "Colour 3 fills four cells of the layer of colour 1. How many colours is it waiting for because of that?" Let them run `example-4`.
- **Looking only for two colours that wait for each other.** Ask: "Could four colours be stuck in a ring, with no pair stuck?" Let them run `pinwheel`.
- **Comparing the printed count with the largest colour number.** Ask: "How many colours are in a grid that holds a single 7?" Let them run `one-cell`.

## Prerequisites

- Finding the first and last row and column where a value appears in a grid.
- Graphs with arrows, stored as a list of neighbours for each node.
- Counting what each node still waits for, and taking the ones that wait for nothing.
