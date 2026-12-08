You get a list of positive integers, `nums`. Two numbers are coprime when their greatest common divisor is 1.

While some pair of neighbours is not coprime, pick such a pair, remove both numbers, and put their least common multiple in their place. Keep doing this until every pair of neighbours is coprime.

The final list does not depend on the order of the merges, so there is only one answer.

Return the final list.

## Constraints

- `1 <= len(nums) <= 10^5`
- `1 <= nums[i] <= 10^5`
- The input is chosen so that every value in the final list is at most `10^8`.
