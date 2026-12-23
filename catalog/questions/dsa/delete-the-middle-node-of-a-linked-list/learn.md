## Pattern

Fast and slow pointers. Two pointers walk the same list, one at twice the speed of the other. When the fast one runs out of list, the slow one is on the middle node.

## Key insight

`slow` has always followed half as many links as `fast`. So the end of the list, which `fast` finds, tells us where the middle is without a count. The node just before `slow` holds the link to change.

## Questions that lead there

1. Show `question`. There are five nodes and positions start at 0. Which one goes? Which goes when there are six?
2. To take a node out, which node's link has to change?
3. How could you find the middle with no cleverness at all? Show `count`, then step through it.
4. Why does `prev` stop one node before the middle?
5. What was the first walk for? Is there a way to know you are halfway without the count?
6. If one pointer follows two links each time another follows one, where is the slow one when the fast one runs out of list? Show `walk`, then step through it.
7. Look at the two rows under the list. What stays true about them at every step?
8. When `slow` reaches the middle, how do you still have the node before it?
9. Where does `fast` stop when the count is even? Show `walk-even`, then step through it. What does the loop have to check?
10. What if the list has only one node? Where is `prev`, and what do you return?

## Traps

- **One node too far on an odd count.** Ask where the middle of five nodes is, counting from zero. Let them run `odd-five-trap`.
- **The first of the two centre nodes on an even count.** Ask which position is the middle of four nodes. Let them run `even-four-trap`. Ending the loop a pass early makes the same mistake.
- **Checking only one way to stop.** The fast pointer can be on the last node or past it. Ask what reading its next node does once it is past the end. Let them run `example-4`.
- **Forgetting the one-node list.** No node is before the middle, so there is no link to change. Let them run `single-node`.
- **Going by value.** Removing every node with the middle value takes too many, because values can repeat. Let them run `all-ones`.

## Prerequisites

- Linked lists: following `next`, and changing a link to take a node out.
- Variables that hold a node, and moving them along the list.
- Dividing by two and rounding down.
