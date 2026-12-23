## Pattern

Depth-first search with backtracking: walk the tree once with one list, add a value on the way in, and take it off on the way out.

## Key insight

While you are inside a node, the list holds exactly the path to that node. Taking the last value off when you leave gets the list ready for the next branch, so no path is ever rebuilt from the root.

## Questions that lead there

1. Show `question`. The root alone is already equal to the target. Is it an answer? Which nodes can end a path?
2. You are standing on a leaf. Can you tell which values are above it?
3. How would you get the path to one leaf with no cleverness at all? Show `per-leaf`, then step through it.
4. Which nodes did all three searches look at? What does that cost with 2,500 leaves?
5. The paths to -3 and to 1 differ in one value. After checking -3, what is the least you must change to get the path to 1?
6. So when does a value join the list, and when does it come off?
7. How can a stack remember that a node still has to be left? Show `one-path`, then step through it to the first match.
8. Why copy the list at a matching leaf, and not store the list itself?
9. At 3 the total is above the target. Why not turn back?

## Traps

- **Counting a path at a node with children.** Ask: "Does the path stop at a leaf?" Let them run `inner-hit-trap`.
- **Stopping after the first answer.** Ask: "What if two leaves both match?" Let them run `two-answers`.
- **Storing the list itself.** Ask what the walk does to that list after the match. Let them run `example-4`.
- **Turning back when the total passes the target.** Ask what a negative value does to the total. Let them run `example-4`.

## Prerequisites

- Binary trees: root, child, leaf.
- Walking a tree with a stack, where the last entry put on comes off first.
