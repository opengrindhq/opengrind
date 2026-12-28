## Pattern

Distances in a fixed tree. Measure each leg from three depths, and find the node where it turns with binary lifting.

## Key insight

The paths from the root to two nodes run together down to their meeting node, the lowest common ancestor. A leg is both depths with that shared part taken off twice. Jumps of 1, 2, 4 and so on find the meeting node in a few steps.

## Questions that lead there

1. Show `question`. Which edges do you cross from 4 to 6? Where does that leg turn?
2. How would you count a leg with only each node's parent and depth? Show `climb`, then step through it.
3. Why must the deeper climber go first?
4. What does this cost on a chain of 100,000 nodes, walking end to end every time?
5. You know the depth of both ends. Is their sum the length of the leg? What did you count that nobody walks?
6. Show `legs`, then step through it. Before each sum, ask for the three depths.
7. So the only thing left to find is the meeting node. The tree never changes. What could you prepare before the walk?
8. You know where each node lands after 1 edge up. How do you get 2 edges, then 4? Show `doubling`, then step through it.
9. One end is 3 deeper. Which jumps lift it by exactly 3? Show `lift`, then step through it.
10. Both ends are equally deep but on different nodes. A jump of 4 takes both to the same node. Is that the meeting node?
11. And if a jump takes them to different nodes, what do you know? Show `together`, then step through it.

## Traps

- **Adding up depths from the root.** Ask: "Where are you standing when the second leg begins?" Let them run `chain-back-forth`.
- **Taking the shared part off once.** Ask how many of the two depths contain it. Let them run `repeats`.
- **Comparing jumps before the depths match.** Ask what the same jump does to two nodes that are not equally deep. Let them run `skewed-path`.
- **Stopping at the first shared landing.** Ask whether a lower node could be shared too. Let them run `branching-lca`.
- **Forgetting the last edge up.** The climbers stop right under the meeting node, not on it. Let them run `star-visits`.
- **A total that is too small a type.** In a language with 32-bit integers, ask how large the total can get. Let them run `chain-visits`.

## Prerequisites

- Rooted trees: parent, depth, and walking out from the root level by level.
- Binary numbers: 3 is 11, which means 2 + 1.
- Filling a table one row at a time.
