## Pattern

Remember where each value first appeared, and look it up when it shows up again.

## Key insight

For any letter, the widest gap runs from its first occurrence to its last. So a single stored position per letter is enough, and each later occurrence is checked against it.

## Questions that lead there

1. For one letter that appears twice, how many characters sit between the two occurrences?
2. If a letter appears three times, which two occurrences give the widest gap?
3. When you meet a letter again, what do you need to know about its earlier position?
4. How many distinct letters can there be? What does that say about the storage?
5. What should the answer be when no letter repeats?

## Traps

- **Counting the two letters.** Ask: "Are the two matching letters part of the gap?" Let them run `two-same`.
- **Measuring from the previous occurrence.** Ask: "Could the widest gap start at an earlier occurrence than the nearest one?" Let them run `nearest-pair-trap`.

## Prerequisites

- Positions in a string and simple distance arithmetic.
- A table keyed by a character.
