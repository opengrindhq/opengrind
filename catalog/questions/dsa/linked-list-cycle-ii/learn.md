## Pattern

Fast and slow pointers on one list, then a restart from the head. When memory is free, a set of the nodes passed does the same job.

## Key insight

When the two pointers meet, fast has followed more links than slow and stands on the same node. So its lead is whole laps of the loop. Put slow back at the head and move both one link a step. The lead stays whole laps, so they are on one node the moment slow enters the loop.

## Questions that lead there

1. Show `question`. If you walk this list from head, which node do you reach a second time first?
2. How would you notice that, with no extra memory and no cleverness? Show `look-back`, then step through it.
3. What does each step repeat? What could answer "have I passed this node?" at once? Show `remember`, then step through it.
4. How much memory does the set take for 10,000 nodes? Can we do without it?
5. Send two pointers, one twice as fast. What happens on a list that ends? Try it by hand on 7, 4, 9, 2, 6.
6. And on a list with a loop? Show `meet` and step through it. Could fast jump past slow?
7. Look at the flat walk at the last step of `meet`. How far ahead is fast? Why must that be whole laps?
8. Is the meeting node where the loop begins?
9. Put slow back at head and leave fast. If both follow one link a step, what happens to the lead? Show `restart`, then step through it.
10. Why can't they meet before slow enters the loop? And why must they be together the moment it does?

## Traps

- **Returning the meeting node.** Ask: "Is the node where they met the first one you reach twice?" Let them run `meeting-point-trap`.
- **Comparing values.** Ask whether two different nodes can hold the same value. Let them run `repeated-values-no-loop`.
- **Following an empty link.** Ask what fast does on the last node, and on an empty list. Let them run `single-node` and `empty`.
- **Leaving fast at two links a step after the restart.** Ask what happens to the lead then. Let them run `loop-in-middle`.

## Prerequisites

- Following a link from one node to the next.
- Telling whether two references point at the same node, not at equal values.
- What a set does: answers "is this in here?" in about constant time.
