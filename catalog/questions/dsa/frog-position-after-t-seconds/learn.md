## Pattern

A depth-first search that notes each vertex's parent, then one walk along the only route in a tree.

## Key insight

Each vertex gets its chance only from its parent, so only the route to the target matters. Divide by the number of ways on at each vertex before the target. An early arrival counts only when the target is a dead end.

## Questions that lead there

1. Show `question`. Where can the frog be after one second, and how likely is each place?
2. The frog is on vertex 3. Which of its neighbours can it jump to, and why not the other?
3. How would you find the chance on every vertex after each second? Show `every-second`, then step through it.
4. What happens to the chance on vertices 4 and 5 after second 2? Why does it not move on?
5. We worked out a chance for all eight vertices. Which of them could ever send any chance to vertex 7?
6. How do you find that route, when the start offers many turns? Show `climb`, then step through it.
7. How many ways on does vertex 6 have, if it has three neighbours? And vertex 1, with two?
8. Show `share-down`, then step through it. The frog arrives at second 3, but we ask about second 5. Why does the chance still count?
9. When does an early arrival not count? Show `cannot-stay`, then step through it.
10. What if the route is longer than the time we have?

## Traps

- **Counting only an arrival at exactly the last second.** Ask: "What does the frog do once it has nowhere to go?" Let them run `leaf-stays`.
- **Counting every early arrival.** Ask: "May the frog wait there?" Let them run `forked-hop-missed`.
- **Counting the parent as a way on.** Ask where the frog has just been. Let them run `forked-deep-leaf`.
- **Taking one away at vertex 1 too.** Ask which vertex the frog came from at the start. Let them run `example-3`.
- **Calling a vertex with one neighbour a dead end.** Ask about vertex 1 when it has a single neighbour. Let them run `start-is-target`.
- **Forgetting that the target can be too far.** Ask how many seconds the route takes. Let them run `line-too-soon`.

## Prerequisites

- A tree as lists of neighbours, and depth-first search from a chosen root.
- Chances of choices made one after another multiply.
