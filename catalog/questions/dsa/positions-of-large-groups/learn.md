## Pattern

Two pointers in the same direction to partition a sequence into contiguous uniform blocks.

## Key insight

A run of identical characters is defined by its start index and the first index where the character changes (or the string ends). By scanning up to index `n`, the end of the string acts as a sentinel character change, ensuring the final group is handled by the exact same logic.

## Questions that lead there

1. How do you recognize when a block of identical characters ends?
2. What is the length of a run starting at index `i` and ending just before index `j`?
3. What is the inclusive end index of that run?
4. How can you handle the last group in the string without duplicating code after the loop?
5. Does a group of size exactly 3 count as large?

## Traps

- **Missing the end-of-string group.** Ending the scan at index `n - 1` without checking the last run fails on `large-at-end`.
- **Strict inequality.** Requiring length strictly greater than 3 excludes valid 3-character groups on `exact-three-chars` and `three-chars-all-equal`.
- **Adjacent large groups.** Failing to reset the start index properly when one large group immediately follows another fails on `adjacent-large-groups`.
- **Same letter, separate groups.** Counting a letter across the whole string, instead of per run, merges the two groups of the same letter on `same-letter-twice`.
- **Single character inputs.** Not supporting strings with fewer than 3 characters fails on `single-char` and `two-chars`.

## Prerequisites

- String traversal with indices.
- Two-pointer techniques for interval tracking.
