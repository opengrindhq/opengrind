## Pattern

Two running counts, one from each end, that are compared at every cut.

## Key insight

Moving the cut one step right adds one letter to the left side, so the left count only grows. The right side's count can be worked out for every cut ahead of time, by one sweep from the far end. Then a single pass from the left finds every cut where the two counts match.

## Questions that lead there

1. For one cut, what are the two counts you need?
2. When the cut moves one step to the right, what changes on the left? What changes on the right?
3. If a letter is on both sides of a cut, how many times does it count on the right side?
4. Could you find the right side's count for every cut with one walk from the end of the string?
5. Once you have those counts, how many cuts do you have to compare?
6. Which cuts are not allowed, and why?

## Traps

- **Working out the right count from the total.** A letter on both sides counts on each side. Let them run `trap-aabb`.
- **Skipping the cut next to the last letter.** That cut leaves one letter on the right, and it is a valid cut. Let them run `trap-ab`.

## Prerequisites

- Counting different items with a set.
- Using a result computed from one end of a list when scanning from the other end.
