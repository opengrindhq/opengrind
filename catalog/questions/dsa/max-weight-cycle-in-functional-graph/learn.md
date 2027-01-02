## Pattern

Visited marking on a graph where each node has exactly one arrow out. Every walk is forced, and a cycle shows itself when a walk comes back to a node it already passed.

## Key insight

Two walks that meet take the same route from there on, so the second one can stop. Write on each node which walk passed it and its place on that walk's path. A walk that meets its own mark has closed a cycle, and the cycle is the path from that place to the end.

## Questions that lead there

1. Show `question`. You stand on a node. How many choices do you have for the next one?
2. If you keep following the arrows, can the walk ever run out? What must happen in the end?
3. Does every walk come back to the node it started from? Look at node 5.
4. How many steps can a cycle have at most? So when can you give up on a start?
5. Show `every-start`, then step through it. Which starts taught us something new?
6. Two walks meet at a node. What can you say about the rest of both routes?
7. So what should a walk do when it reaches a node an earlier walk passed? How would it know?
8. A walk reaches a node it passed itself. Which weights on its path belong to the cycle?
9. Show `mark-walks`, then step through it. Before each walk ends, ask which of the two endings it will be.
10. Which starts can we skip altogether? Show `each-once`, then step through it.

## Traps

- **Starting from one node only.** Ask whether node 0 has to lead to every cycle. Let them run `two-cycles-apart`.
- **Adding the way into the cycle.** Ask whether the first node of the walk always belongs to the cycle. Let them run `tail-into-cycle`.
- **Reading a meeting with an earlier walk as a cycle.** Ask whose mark is on the node they reached. Let them run `example-2`.
- **Starting the best total at 0.** Ask what the answer is when every cycle has a negative total. Let them run `one-node-loop`.

## Prerequisites

- Reading a list as arrows, from each position to the position its value names.
- Following arrows with a loop, and stopping at a repeat.
