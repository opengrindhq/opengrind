## Pattern

Depth-first search with backtracking over every path, then dynamic programming over subsets. A state is the set of vertices visited and the vertex the path stands at. The set is stored as a bitmask.

## Key insight

Two paths that visited the same vertices and stand at the same vertex can go on in exactly the same ways. The longer one stays ahead, so it is the only one worth keeping.

## Questions that lead there

1. Show `question`. How long is the blue path? Can you find a longer one from the same start?
2. What happens if you take the longest edge at every step? Is that the best path here?
3. With at most ten vertices, what could you do with no cleverness at all?
4. When the path steps back from a vertex, what should happen to its mark? Show `every-path`, then step through it.
5. What if the marks stayed on? Ask for a guess, then show `never-freed` and step through it.
6. Go back to the last step of `every-path`. What do the pink path and the orange path have in common? Could the pink one ever do better from there?
7. So what is the least you must remember about a path, to know how it can go on?
8. Show `visited-sets`, then step through it. Why are some boxes dots?
9. Row {0, 1, 2} holds two numbers, 6 and 7. Why not keep only the 7?
10. Stop where two paths land in one box. Which one do we keep, and why is dropping the other safe?
11. Why is a row final by the time we take it?
12. How could one number stand for a set of vertices, so it can index the table?

## Traps

- **Leaving a mark on.** Ask: "The path has left this vertex. Who else may need it?" Let them run `global-visited-trap`.
- **Taking the longest edge at every step.** Ask where that edge leads next. Let them run `example-4`.
- **Reading only the row with every vertex.** Ask whether a path has to visit them all. Let them run `long-spur`.
- **Accepting a tie.** Ask what the answer is when the longest path equals k. Let them run `single-edge-tie`.
- **Stepping on a visited vertex.** Ask whether a walk round a triangle and back is a path. Let them run `triangle-tie`.

## Prerequisites

- A graph as a grid of edge lengths.
- Recursion, and undoing a change on the way back.
- Setting and testing single bits of a number.
