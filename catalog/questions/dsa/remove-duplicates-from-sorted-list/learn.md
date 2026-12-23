## Pattern

One pointer that walks a linked list, stays on the last node kept, and links past the nodes to drop.

## Key insight

In a sorted list, equal values stand side by side. So comparing a node with the next one finds every copy, and nothing has to be remembered. The pointer moves only when the next value is different.

## Questions that lead there

1. Show `question`. Which nodes have to go, and how many of each value stay?
2. If the list were not sorted, what would you have to remember to spot a copy?
3. It is sorted. Where can the copies of a value be?
4. So which two nodes do you need to compare? Show `walk` at its start.
5. The next node is a copy. Which link do you change, and where should it lead? Step `walk` once.
6. After that link changes, should `node` move, or stay and compare again? Why? Step `walk` until `node` moves.
7. When `node` does move, how do you know no copy of the old value comes later?
8. What if `node` moved on after every link? Let them guess the result, then show `too-soon` and step through it.
9. What happens when the copy is the last node? Step `walk` to its end.

## Traps

- **Moving on right after linking past a copy.** Ask: "Has the new next node been compared yet?" Step through the second run picture, then let them run `run-of-three`.
- **Dropping every copy.** Ask what should remain of a value that appears twice. Let them run `run-trap`.
- **Stopping one node early.** Ask what happens to the last two nodes. Let them run `end-pair-trap`.
- **Reading past the end.** An empty list has no first node, and the last node has no next one. Let them run `empty-list`.

## Prerequisites

- Singly linked lists: nodes, the link to the next node, and the head.
- Dropping a node by changing the link of the node before it.
