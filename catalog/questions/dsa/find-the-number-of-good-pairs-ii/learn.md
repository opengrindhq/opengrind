## Pattern

Counting pairs that satisfy a divisibility rule, where many pairs share the same target.

## Key insight

The answer for a target depends only on the target, not on which nums2 value produced it. Tally the values of nums1 once, and each target then costs one sum over its multiples.

## Questions that lead there

1. Write the direct method: how many pairs does it check at the limits, and what does each check depend on?
2. If the same nums2 value shows up many times, does its work change?
3. For one target t, which values of nums1 does it divide? Can you list them without testing every value?
4. How could you know the tally for each value without scanning nums1 again and again?
5. What happens to the total when a target is bigger than every value in nums1?

## Traps

- **Forgetting k.** Ask: "What does k do to the number the first value has to divide?" Let them run `multiplier-matters` and `one-in-each`.
- **Merging repeated values.** Ask: "If a value appears three times in the first list, how many pairs does it make?" Let them run `copies-of-one-value`.

## Prerequisites

- Counting with an array or a map.
- Divisibility and multiples.
- Recognising that a total can be larger than 32 bits.
