You are given an array `nums` of positive integers. A subset is picked by position, so two subsets are different when they use different positions, even if their values match.

A number is square-free when no square greater than 1 divides it. For example, `30` is square-free, while `18` is not, because `9` divides it.

A subset is square-free when the product of its values is square-free. Count the non-empty subsets of `nums` that are square-free. The count can be large, so return it modulo `1000000007`.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 30`
