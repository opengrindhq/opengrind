## Pattern

A dummy node in front of the head, and two pointers in one direction: one on the last node kept, one that skips whole runs of equal values.

## Key insight

In a sorted list, equal values stand side by side. So one comparison with the next node tells if a value repeats. If it does, the whole run goes: link the last kept node to whatever comes after it.

## Questions that lead there

1. Show `question`. Which nodes stay? What happens to the first copy of a repeated value?
2. With no cleverness, how would you find out whether a node's value appears again? Show `count-again`, then step through it.
3. The two 4s are counted separately. How could you count every value just once? Show `look-up`, then step through it.
4. Neither way uses the fact that the list is sorted. Where can the copies of a value be?
5. So what is the least you must look at to know whether a value repeats?
6. When a value does repeat, how far should you move before linking the list back together? From which node do you link?
7. The first node of this list has to go. What comes before it? Show `walk` at its start, then step it once.
8. When the next node is different, which pointers move, and where to? Step `walk` to its end.
9. After dropping a run, should `prev` move onto the node that follows? Let them guess, then show `back-to-back` and step through it.
10. What goes wrong if `prev` starts on the head instead? Show `no-dummy` and step through it.
11. Which node do you return, and why not `head`?

## Traps

- **Starting without a dummy node.** Ask what the pointer on the last kept node can link from when the first node must go. Step through the picture with no dummy node, then let them run `trap-head-run`.
- **Keeping one copy.** Ask what should be left of a value that appears twice. Let them run `trap-inner-pair`.
- **Skipping only a pair.** Ask what happens to the third copy. Let them run `middle-run`.
- **Moving the kept pointer after dropping a run.** Ask: "Has anyone checked that node yet?" Step through the picture with two runs in a row, then let them run `alternating-runs`.

## Prerequisites

- Singly linked lists: nodes, the link to the next node, and the head.
- Dropping a node by changing the link of the node before it.
