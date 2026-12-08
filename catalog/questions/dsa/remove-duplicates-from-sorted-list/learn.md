## Pattern

One pointer that walks a list and decides, for each node, whether to keep it or relink around it.

## Key insight

In a sorted list, repeated values sit next to each other. So one comparison between a node and the next one is enough. When they match, relinking the node past the duplicate removes it, and the walk only moves forward once the next value is new.

## Questions that lead there

1. Where do the equal values sit in a sorted list?
2. So which node do you need to compare with which?
3. When two neighbours match, which pointer changes, and what does it point to?
4. After you relink, should you move forward, or check the new next node first? Why?
5. What happens at the last node of the list?

## Traps

- **Dropping every copy.** Ask what should remain of a value that appears three times. Let them run `run-trap`.
- **Stepping forward right after a relink.** Ask: "Is the node that now follows known to be different?" Let them run `run-of-three`.
- **Stopping one node early.** Ask what the last pair of nodes needs. Let them run `end-pair-trap`.

## Prerequisites

- Singly linked lists: nodes, next pointers, and the head.
- Walking a list with one pointer, and relinking a node around another.
