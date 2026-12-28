## Pattern

Binary search on a count, where a shortest-path search tests each count.

## Key insight

Turn the unknown edges down from the largest weight to 1 in a fixed order, and the distance never rises. One edge takes it from over the target to not over. Only that edge needs a weight of its own: the target minus the rest of its route.

## Questions that lead there

1. Show `question`. Which edges can we change, and what must come out as exactly 10?
2. If you pick one route and pad it to 10, what could go wrong?
3. What does making an edge heavier do to the shortest distance? Can it ever make it shorter?
4. So which weights give the longest distance we can get, and which give the shortest? When is there no answer?
5. How could we walk from one extreme to the other, one edge at a time? Turn down A, then B, and work out the distance after each.
6. B took the distance from 13 to 7. What do we know about every route that doesn't use B?
7. Which parts of a route through B don't depend on B's weight? Show `set-edge`, then step through it.
8. Why do we try B in both directions?
9. There can be 4,950 unknown edges. The distance never rises as more of them are turned down. How could one measurement rule out half of the counts? Show `halve-count`, then step through it.

## Traps

- **Padding one route.** Another route can stay shorter. Ask: "Which route is the shortest after you raise that edge?" Let them run `fixed-shortcut`.
- **Skipping the check with every unknown edge at 1.** The target may be too small to get to. The one-at-a-time walk then never stops, and the binary search gives a weight of 0 or less. Let them run `target-too-small`.
- **Skipping the check at the largest weight.** A known route may already be shorter than the target. Let them run `fixed-shortcut` again without that check.
- **Crossing the edge one way only.** The input may list the edge against the direction the route takes. Let them run `example-4`.
- **Turning the later edges down as well.** They must stay at the largest weight, or they open a short cut. Let them run `example-3`.
- **Forgetting the 1 the edge already has.** The gap to the target is added to 1, not to 0. Let them run `example-1`.
- **Distances in 32 bits.** Two edges at the largest weight add up to 4 billion, which overflows in C++ and Java. Ask what `example-1` returns then.

## Prerequisites

- Shortest paths in a weighted graph with Dijkstra's algorithm and a heap.
- Binary search for the first position where a condition holds.
