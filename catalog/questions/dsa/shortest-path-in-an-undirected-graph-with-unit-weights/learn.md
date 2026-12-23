## Pattern

Breadth-first search with a queue: shortest distances from one start when every edge has the same length.

## Key insight

A queue takes vertices nearest first. So the first time a vertex is reached, its distance is already the shortest, and it never has to change.

## Questions that lead there

1. Show `question`. Which vertices are one edge from vertex 0? Which are two?
2. Vertex 3 can be reached both ways round the ring. How long is each way?
3. If you know the distance of one end of an edge, what do you know about the other end?
4. What if you apply that to every edge, again and again? Show `sweeps`, then step through it.
5. Why did vertex 3 get a distance that was too long at first?
6. In what order should vertices be taken, so that the first distance written is right?
7. Which structure gives vertices back in the order they joined? Show `layers`, then step through it.
8. When vertex 2 looks at vertex 3, why is it safe to leave vertex 3 alone?
9. What if a stack replaced the queue? Show `depth-first`, then step through it.
10. Back in `layers`, what does vertex 5 hold at the end, and why?

## Traps

- **Going deep first.** Ask: "Does the first path you find to a vertex have to be the shortest?" Let them run `triangle-trap`.
- **Storing an edge one way only.** Ask whether vertex 0 can reach vertex 1 when the edge is written as 1 then 0. Let them run `reversed-trap`.
- **Overwriting a distance on a second visit.** Ask what a later arrival could offer. Let them run `ring-six`.
- **Giving unreached vertices a distance.** Ask what such a vertex should show. Let them run `isolated-source`.

## Prerequisites

- Neighbor lists: for each vertex, the vertices its edges lead to.
- A queue, where the first in is the first out.
