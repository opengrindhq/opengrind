## Pattern

Fast and slow pointers on one list, then one counted trip round the loop. When memory is free, a table from each node to its step number does the same job.

## Key insight

Once both pointers are in the loop, fast comes one link nearer to slow each step, so they must meet. The meeting node is surely in the loop. One trip round from it, counting each node, gives the length.

## Questions that lead there

1. Show `question`. If you follow the links from head, which nodes do you keep going round?
2. How could you notice that you are back on a node you have passed?
3. Suppose you number each node by the step you first reach it. What would you subtract when you reach one again? Show `step-numbers`, then step through it.
4. How much memory does the table take for 100,000 nodes? Can we do without it?
5. Suppose someone hands you one node that is surely in the loop. How would you count the loop from there?
6. So how do we find such a node? Send two pointers, one twice as fast. Show `meet` and step through it until both are in the loop.
7. What happens to the gap between them now, each step? Could fast jump past slow? Step on to the meeting.
8. How many steps did they take to meet? Is that always the length of the loop? Show `steps-to-meet`, then step through it.
9. Leave slow there and send another pointer round. Show `count`, then step through it. Why does the count start at 1?
10. What does fast do when no node links back? Show `run-off`.

## Traps

- **Returning the steps to the meeting.** Ask: "Which of slow's steps were spent before it reached the loop?" Let them run `long-tail-trap`.
- **Storing values in the table.** Ask: "Can two different nodes hold the same value?" Let them run `repeated-values-trap`.
- **Counting one too few.** Ask which node the count should end on, and what it gives when a node links to itself. Let them run `one-node-loop`.
- **Following an empty link.** Ask what fast does when it is on the last node. Let them run `one-node-no-loop`.

## Prerequisites

- Following a link from one node to the next.
- Telling whether two references point at the same node, not at equal values.
- What a table does: finds what is stored for a key in about constant time.
