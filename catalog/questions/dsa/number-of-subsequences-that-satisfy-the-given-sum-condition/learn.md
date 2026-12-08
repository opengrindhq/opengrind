## Pattern

Sorted values, where the smallest and largest chosen values decide a count, and each fixed smallest value gives a count of free choices.

## Key insight

Once the smallest value of a subsequence is fixed, the values between it and the largest allowed partner are free to be in or out. That free choice is a power of two, so the whole span is counted in one step.

## Questions that lead there

- If the list were sorted, which two values would decide whether a subsequence counts?
- Once the smallest value is fixed, how many subsequences share it and stay within the target?

## Traps

- Running the pointers before sorting skips valid pairs: `unsorted-trap`.
- Counting only subsequences that use both ends misses the rest: `two-small`.
- Returning the total without the final reduction: `all-ones-large`.

## Prerequisites

Sorting, two pointers moving inward, and counting subsets with powers of two.
