## Pattern

A group is paid at one rate, set by its most demanding member. Fix that member first, then pick the group that is cheapest at that rate.

## Key insight

If workers are swept from lowest rate to highest, the current worker is the most demanding one so far, so the whole group can be paid at its rate. The only choice left is which k qualities to keep, and the best k are the smallest, so the one to drop is always the largest.

## Questions that lead there

1. What decides what each member of a group must be paid? Which worker's rate is that?
2. If you fix that worker, which other workers can join, and which should you choose?
3. In what order should you look at the workers, so each one is the newest and highest rate?
4. As the group grows past k, which member should leave, and why?
5. How would you keep the total quality up to date as members come and go?

## Traps

- **Taking the first k by rate.** Ask: "Could a worker later in the order, with a small quality, make the group cheaper?" Let them run `first-k-trap`.
- **Dropping the smallest quality.** Ask which member costs the most to keep. Let them run `min-heap-trap`.

## Prerequisites

- Sorting by a computed key.
- Heaps, and the difference between a max-heap and a min-heap.
- Proportional pay, and why the highest rate in a group sets the price.
