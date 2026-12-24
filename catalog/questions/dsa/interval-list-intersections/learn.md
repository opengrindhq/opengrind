## Pattern

Two pointers, one through each sorted list, where each step drops the range that ends first.

## Key insight

The range that ends first is finished. Every later range of the other list starts after both current ranges have ended, so it can meet none of them.

## Questions that lead there

1. Show `question`. Pick one black bar and one blue bar. How do you tell whether they share a number?
2. What are the first and last numbers they share, in terms of the two starts and the two ends?
3. What happens to that rule when the two ranges share nothing?
4. How would you find every shared part with no cleverness at all? Show `every-pair`, then step through it.
5. How many pairs is that with a thousand ranges in each list? How many of them looked worth comparing?
6. Show `walk`, but do not step yet. Of the two boxed ranges, which ends first?
7. Where must the next range of the other list start? Can the range that ended first reach it?
8. So which range can you drop, and which must you keep? Step through the rest of `walk`.
9. What if both ranges end at the same number?
10. What is left to do when one list runs out?

## Traps

- **Always moving the first list.** Ask: "Which range is still open to meet the next one?" Let them run `advance-trap`.
- **Losing a single shared number.** Ask whether a closed range holds its own end. Let them run `touch-at-point`.
- **Expecting one shared part per range.** Ask how many ranges one long range can meet. Let them run `contained`.
- **Recording an empty part.** Ask what the later start and the earlier end are for `[1, 2]` and `[3, 4]`. Let them run `no-overlap`.

## Prerequisites

- The larger and the smaller of two numbers, with max and min.
- Moving an index through a list with a while loop.
