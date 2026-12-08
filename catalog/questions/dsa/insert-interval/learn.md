## Pattern

With a sorted list, the intervals that a new one changes always form one run next to where it goes. Find the run, merge it, and keep the rest.

## Key insight

The intervals are sorted and do not overlap, so the new interval can only touch a single run of neighbours. Everything before the run ends too early to matter, and everything after starts too late.

## Questions that lead there

1. If the list is sorted, where could the new interval go?
2. Which intervals end before the new one starts? Can any of them change?
3. Which intervals overlap the new one? How are they related to each other?
4. What is the combined interval for that run?
5. What happens when intervals only touch at an end?
6. After the run, do you need to compare anything again?

## Traps

- **Touching at an end.** Ask whether `[1, 3]` and `[3, 5]` share a point. Let them run `touch-at-start`.
- **Merging only one.** Ask how many intervals the new one can overlap. Let them run `merge-several-middle`.
- **Empty list.** Ask what the answer is with nothing to merge. Let them run `empty-list`.

## Prerequisites

- Sorted lists and a single pass over them.
- Comparing two closed ranges for overlap.
