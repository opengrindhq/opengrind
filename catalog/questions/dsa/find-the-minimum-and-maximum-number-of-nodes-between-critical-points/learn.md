## Pattern

One pass over a list, with a few numbers kept about the points found so far.

## Key insight

Any two turning points are at some positions in the list. The closest pair is always two neighbours in the list of turning points, so the smallest gap comes from consecutive points. The widest spread is the distance from the first turning point to the last one. Nothing else needs to be stored.

## Questions that lead there

1. To decide whether one node is a turning point, which two nodes do you look at?
2. Why does a node with an equal neighbour not count?
3. What two numbers does the answer need, and how do they relate to the positions of the turning points?
4. As you walk, which turning point do you need to remember, and which one can you let go of?
5. If you know the positions of all turning points, which pair gives the smallest gap?
6. Which pair gives the largest spread, and does it have to be next to each other?

## Traps

- **Counting equal neighbours.** Ask: "Is a node in a flat run higher than both of its neighbours?" Let them run `plateau-trap`.
- **Measuring only neighbouring turning points.** Ask: "Could two turning points that are not next to each other be further apart?" Let them run `spread-trap`.

## Prerequisites

- Walking a linked list with a previous and a current node.
- Comparing a value with both of its neighbours.
- Keeping a running minimum.
