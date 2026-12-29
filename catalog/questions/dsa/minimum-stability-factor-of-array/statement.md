You are given a list of integers `nums` and a budget `max_c`. You may overwrite at most `max_c` entries, each with any integer you choose.

A slice is a run of neighbouring entries. It is good when the greatest common divisor (GCD) of its entries is 2 or more. A single entry is a slice too, and its GCD is the entry itself.

<figure data-figure="question"></figure>

The stability factor is the length of the longest good slice, or 0 when no slice is good. Return the smallest stability factor you can reach.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `0 <= max_c <= nums.length`
