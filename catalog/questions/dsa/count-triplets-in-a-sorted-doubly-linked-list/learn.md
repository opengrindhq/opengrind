## Pattern

Fix one item, then search the rest of a sorted sequence from both ends.

## Key insight

The list is sorted, so the sum of the first node and the two pointers says which pointer to move. A total that is too small can only improve by moving the front forward. A total that is too big can only improve by moving the back backward.

## Questions that lead there

1. How many triplets are there for 1000 nodes? What does checking all of them cost?
2. If the first node is fixed, what must the other two nodes add up to?
3. Where do you start looking for the other two, and why?
4. When the sum is too small, which pointer can you safely move? Why not the other one?
5. Once a node has been passed over this way, can it still be part of a triplet for this first node?
6. For the next first node, what do you need to restart?

## Traps

- **Stopping at the first match.** Ask: "Can the same first node be part of two different triplets?" Let them run `trap-several-pairs`.
- **Skipping the last pair.** Ask: "When the front and back markers sit next to each other, have you checked their sum?" Let them run `three-adjacent`.
- **No answer at all.** Ask: "What should come back when no triplet adds up?" Let them run `one-node`.

## Prerequisites

- Walking a linked list, and following a `prev` link.
- Why a sorted list lets you move a pointer with confidence.
