## Pattern

Search over positions in a sorted array, where one check tells you which side of the answer to keep.

## Key insight

Compare each value with where it would sit in the full progression. Before the gap every value matches. After the gap every value is one step too far. So the first mismatch marks the gap, and the missing value is the expected value there.

## Questions that lead there

1. If the missing value were put back, how many values would the progression have?
2. How big is one step, then? Which two ends give it safely?
3. At index 1, what does the value tell you about the gap?
4. Is there a point where the matches stop and the mismatches start? Can they start again?
5. If the middle element matches, where is the gap?
6. How many checks does it take to find the first mismatch?

## Traps

- **Reading the step from the first two values.** Ask what happens if the gap sits right after the first value. Let them run `missing-second`.
- **Dividing by one less than the count of values.** Ask how many steps the full progression has from its first value to its last. Let them run `divisor-trap`.

## Prerequisites

- Arithmetic progressions: the common step and the n-th term.
- Searching a sorted array by checking the middle element.
