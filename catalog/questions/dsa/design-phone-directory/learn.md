## Pattern

Hand out the smallest free item from a pool that changes over time: a counter for items never used, and a min-heap for items given back.

## Key insight

Items never handed out are all free and sit above every item already used. Items given back are all below that counter. So the smallest free item is either the smallest given-back item or the counter, and neither needs a scan.

## Questions that lead there

1. If get scans every number from the start, what does one call cost when most numbers are taken?
2. Which numbers are free at any moment? Where do the never-used ones sit compared with the used ones?
3. When a number is released, where can it sit relative to the counter?
4. What should happen if a number is released twice in a row?
5. After a number is released, what should check report, and what should get be able to hand out?

## Traps

- **Releasing a number twice.** A number that is already free must not go onto the heap again. Let them run `trap-double-release`.
- **Never reusing released numbers.** A counter alone runs out too early. Let them run `trap-reuse-released`.
- **Reporting a released number as taken.** check looks at the current state. Let them run `trap-check-after-release`.

## Prerequisites

- A min-heap: push, and pop the smallest item.
- A flag per item, and why one flag per number is enough to answer check.
