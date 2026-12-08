Given an array of distinct integers `nums` and an integer `k`, find the one element `nums[i]` whose partner is missing from the array.

The partner of an element is `nums[i] XOR k`, the bitwise exclusive-or of that element and `k`. The partner is missing when no element of the array equals it. The input always contains exactly one element whose partner is missing. Return that element.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `1 <= k <= 10^9`
- All values in `nums` are distinct.
- Exactly one element has a missing partner.
