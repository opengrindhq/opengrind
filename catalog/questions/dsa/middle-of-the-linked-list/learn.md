## Pattern

Fast and slow pointers. Two pointers walk the same list, one at twice the speed of the other. When the fast one runs out of list, the slow one is on the middle node.

## Key insight

`slow` has always followed half as many links as `fast`. So the end of the list, which `fast` finds, tells us where the middle is without a count.

## Questions that lead there

1. Show `question`. Which node is the middle of five? Which one do we return when there are six?
2. What do we hand back: a value, a new list, or a node?
3. How would you find the middle with no cleverness at all? Show `count`, then step through it.
4. With `count` nodes, how many links from the head is the middle? Try it for five nodes and for six.
5. What was the first walk for? Is there a way to know you are halfway without the count?
6. If one pointer follows two links each time another follows one, where is the slow one when the fast one runs out of list? Show `walk`, then step through it.
7. Look at the two rows under the list. What stays true about them at every step?
8. Where does `fast` stop when the count is even? Show `walk-even`, then step through it.
9. So what does the loop have to check before `fast` moves?
10. What happens with only one node?

## Traps

- **Stopping on the first middle node.** The loop ends a pass early on an even count. Ask which of the two middle nodes the question wants. Let them run `first-middle-trap`.
- **Rounding the half up.** Ask how many links lead from the head to the middle of five nodes. Let them run `ceil-trap`.
- **Checking only that the fast pointer has a next node.** On an even count the fast pointer ends up past the last node, where there is no next to ask for. Let them run `four-nodes`.
- **Checking only the fast pointer itself.** On an odd count it is on the last node and can't follow two links. Let them run `one-node`.

## Prerequisites

- Linked lists: following `next` from node to node, and knowing that the last node links to nothing.
- Variables that hold a node, and moving them along the list.
- Dividing by two and rounding down.
