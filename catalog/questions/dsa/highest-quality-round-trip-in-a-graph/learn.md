## Pattern

Depth-first search with backtracking: grow one trip a road at a time, and undo each step before trying the next.

## Key insight

Every road takes at least 10 seconds and a trip has at most 100. So a trip crosses at most ten roads, and every trip can be tried. A count for each node says whether the trip already holds it, so its value is added once.

## Questions that lead there

1. Show `question`. Which trips could we make in 70 seconds, and what does each collect?
2. Can a trip visit a node twice? When does it have to?
3. Every road takes at least 10 seconds. How many roads can one trip cross?
4. How would you try every trip with no cleverness at all? Show `every-trip`, then step through it.
5. What work do two trips repeat when they start the same way?
6. Suppose you keep only one trip and its total. What must you know before adding a node's value?
7. What must you undo when you back up? Show `one-trip`, then step through it to where the trip backs up to the start.
8. The trip is home with seconds left. Is it finished?

## Traps

- **Adding a value on every visit.** Ask: "You go out to node 1 and back twice. How much did you collect?" Let them run `revisit-trap`.
- **Never visiting a node twice.** Ask how the trip gets home from a dead end. Let them run `middle-prize`.
- **Not lowering the count when backing up.** Later trips then get nothing for a node they visit for the first time. Let them run `wide-gap-times`.
- **Setting the count to 0 when backing up.** The trip may still hold the node from an earlier visit. Ask what the count should go back to, and let them run `revisit-trap`.
- **Stopping at the first return home.** Let them run `example-4`.
- **Scoring a trip that isn't home.** Let them run `chain-deep`.

## Prerequisites

- Storing a graph as a list of roads for each node.
- Recursion, and undoing a change after a call returns.
