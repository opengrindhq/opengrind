## Pattern

Fast and slow pointers to find a loop, a second walk to find where it begins, and one trip round it to find the link to cut. When memory is free, a set of the nodes passed does the same job.

## Key insight

The link to cut is the one inside the loop that leads back to where the loop begins. The meeting node is whole laps of links from the head. So a walk from the head and a walk from the meeting node, one link a step each, come together where the loop begins.

## Questions that lead there

1. Show `question`. If you walk from head, how would you know you have come round again?
2. What could you keep to notice that? Show `remember`, then step through it.
3. At the last step of `remember`, which node holds the link to cut? What did we need to keep to reach it?
4. How much memory does the set take for 100,000 nodes? Can we do without it?
5. Send two pointers, one twice as fast. What happens on a list that ends? And on one with a loop? Show `meet`, then step through it.
6. They have met. Can we cut the link right there? Show `cut-too-soon`, then step through it. Which nodes are lost, and why?
7. So which link must go? Which node does it lead to?
8. Go back to the last step of `meet`. How far ahead is fast on the flat walk? So how far is the meeting node from head?
9. Start one pointer at head and one at the meeting node, one link a step each. What happens to the lead? Show `find-start`, then step through it.
10. Two links lead to that node. How do we find the right one? Show `cut`, then step through it.

## Traps

- **Cutting after the meeting node.** Ask: "After that cut, which nodes can you still reach from head?" Let them run `whole-loop-head`.
- **Looking for the closing link from the head.** Ask which link to the loop's first node comes first on that walk. Let them run `middle-entry`.
- **Comparing values.** Ask whether two different nodes can hold the same value. Let them run `equal-values`.
- **Following an empty link.** Ask what fast does on a list of one node. Let them run `single-plain`.

## Prerequisites

- Following a link from one node to the next, and changing it.
- Telling whether two references point at the same node, not at equal values.
- What a set does: it answers "is this in here?" in about constant time.
