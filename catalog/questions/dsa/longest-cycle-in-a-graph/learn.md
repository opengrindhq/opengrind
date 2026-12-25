## Pattern

Visited marking on a graph where each node has at most one arrow out. Every walk is forced, and a loop shows itself when a walk comes back to a node it already passed.

## Key insight

Two walks that meet take the same route from there on, so the second one can stop. Write on each node which walk reached it and at which step. A walk that meets its own label has closed a loop, and the loop's length is the step now minus the step written there.

## Questions that lead there

1. Show `question`. You stand on a node. How many choices do you have for the next one?
2. If you keep following the arrows, what are the only ways the walk can end?
3. The walk comes back to a node it passed. What must you have written down to know how long the loop is?
4. Do the first nodes of the walk always belong to the loop? Show `every-start`, then step through the first two starts.
5. Step on. Which starts taught us something new? How much work is that when 100,000 nodes sit on one loop?
6. Two walks meet at a node. What can you say about the rest of both routes?
7. So what should a walk do when it reaches a node an earlier walk passed? How would it know?
8. Show `label-walks`, then step through it. Before each walk ends, ask which of the three endings it will be.
9. Which starts can we skip altogether? Show `each-once`, then step through it.

## Traps

- **Starting from one node only.** Ask whether node 0 has to lead to every loop. Let them run `start-zero-trap`.
- **Counting the way into the loop.** Ask whether the first node of the walk always belongs to the loop. Let them run `tail-trap`.
- **Reading a meeting with an earlier walk as a loop.** Ask whose steps are written on the node they reached. Let them run `joins-earlier-walk`.
- **Returning 0 when there is no loop.** Ask what the answer is when every walk runs out of arrows. Let them run `all-dead-ends`.

## Prerequisites

- Reading a list as arrows, from each position to the position its value names.
- Following arrows with a loop, and stopping at a repeat.
