## Pattern

Choose which items to keep when you may remove any of them, and keep each value at most once.

## Key insight

Deleting lets you gather any set of elements into one run, so the order stops mattering. A run can hold a value only once, so keep one copy of each positive value. If nothing is positive, the best run is the largest single element.

## Questions that lead there

1. If you may delete anything, does the position of a value still matter?
2. Can the run contain the same value twice?
3. Is a negative value ever worth keeping when a positive one is available?
4. If every value is negative, what is the best run?
5. So what do you need to add up, once each value is handled?

## Traps

- **Sliding a window over the list.** Ask: "Could you join the values on either side of a repeat if you deleted the repeat?" Let them run `window-trap`.
- **Summing every positive.** Ask whether a repeated value can be counted twice. Let them run `positives-trap`.
- **Forgetting the all-negative case.** Ask what the best run is when no value is positive. Let them run `all-negative`.

## Prerequisites

- Sets for remembering values already seen.
- Running sums over a list.
- Why a choice that only adds to a total is safe to make greedily.
