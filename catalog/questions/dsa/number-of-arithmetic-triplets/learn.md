## Pattern

Hash set lookup to detect fixed-offset arithmetic sequences.

## Key insight

In a strictly increasing array, each element is unique. For any potential starting value `x`, the required second and third values are uniquely determined as `x + diff` and `x + 2 * diff`. Checking membership in a hash set achieves linear time.

## Questions that lead there

1. Given the first number `x` and a difference `diff`, what must the second and third values be?
2. Does the strictly increasing property guarantee that elements cannot repeat?
3. How can you test whether a specific value exists in an array in O(1) time?
4. Do the three elements need to be adjacent in `nums`, or can other numbers appear between them?

## Traps

- **Checking only the endpoints.** Verifying that `x + 2 * diff` exists without checking that `x + diff` is also present fails `first-and-third-match-trap`.
- **Assuming elements must be adjacent.** Only examining consecutive indices `(i, i + 1, i + 2)` instead of any `i < j < k` fails `typical-arithmetic`.
- **Mismatched second difference.** Testing that only one adjacent pair has difference diff instead of both fails `two-step-trap`.

## Prerequisites

- Hash sets and O(1) average lookup.
- Properties of arithmetic progressions.
