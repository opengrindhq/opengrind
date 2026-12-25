## Pattern

Counting pairs where one number divides another. Tally one list by value, then let each target visit only the values it divides.

## Key insight

A target `t`, a number of `nums2` times `k`, divides only `t`, `2t`, `3t` and so on. With a tally of `nums1`, its good pairs are the sum of those slots. Every other slot can be skipped, and a repeated target reuses its answer.

## Questions that lead there

1. Show `question`. Take the first number of each list. How do you decide whether that pair is good?
2. How would you count the good pairs with no cleverness at all? Show `every-pair`, then step through it.
3. How many divisions is that for two lists of 100,000 numbers?
4. Take the target 9. Name the values it divides, smallest first. How do you get from one to the next?
5. For each of those values, what do you need to know about `nums1`?
6. How could you have that ready without reading `nums1` again for every target? Show `tally-slots` and step through the blue slots.
7. Which slots should the target 9 read? Step on to check, then ask the same for the target 6.
8. Why does skipping the slots in between lose nothing?
9. What if the same target comes up again? What if a target is above the largest value in `nums1`?
10. If the targets were 1, 2, 3 and so on, about how many slots would each one read?

## Traps

- **Forgetting k.** Ask: "Is 12 with 2 a good pair when k is 4? Which number has to divide 12?" Let them run `multiplier-matters`.
- **Merging repeated values.** Ask: "If 4 appears three times in nums1, how many pairs does it make with one 2?" Let them run `copies-of-one-value`.
- **Reading past the end of the tally.** Ask: "The target is 10 and the largest value is 3. Is there a slot 10?" In Java, let them run `no-match` without the check for a target that is too large.
- **Keeping the total in 32 bits.** Ask: "Every number in two lists of 100,000 is 1, and k is 1. How many good pairs?" In C++ or Java, let them run `all-ones-large`.

## Prerequisites

- Counting with an array, one slot per value.
- Divisibility and remainders.
- Knowing that a count can be too big for 32 bits.
