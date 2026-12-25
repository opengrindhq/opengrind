## Pattern

A simulation that turns out not to need simulating. Look for what an event really changes, and ignore the rest.

## Key insight

Just after a meeting, one ant leaves that spot going left and one going right, exactly as if they had walked through each other. So every walk can be treated as straight, and the last fall is the longest straight walk.

## Questions that lead there

1. Show `question`. If the plank held one ant, when would it fall?
2. What makes several ants harder?
3. How would you play the walk out with no cleverness? Can two ants meet between two positions?
4. Show `meetings` and step to second 1. Which way does each ant leave the spot where they met?
5. If they had walked through each other, what would you see at that spot instead?
6. Step on to the end. Why do the lines above bend while the lines below stay straight?
7. Does the question care which ant is on which line?
8. So when does a straight walk to the left end? And one to the right? Show `walks`, then step through it.
9. Ant C starts at 5 walking left. Is second 5 when that ant itself falls?

## Traps

- **Measuring to the nearer end.** Ask which end an ant at 1 walking right falls off. Let them run `nearest-edge-trap`.
- **Measuring every ant from the left end.** Ask how far a right walker near the right end still has to go. Let them run `far-right-trap`.
- **Playing it out in whole steps.** Two ants one apart jump past each other and never turn. Let them run `meet-in-middle`, and look at where the two ants turn.

## Prerequisites

- Reading a list once and keeping a maximum.
- Moving a simulation on one second at a time.
