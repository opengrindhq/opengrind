You are given an array `nums` of positive integers. Count the non-empty subsets of `nums` whose product is square-free.

A number is square-free when no square greater than 1 divides it. For example, `30` is square-free. `18` is not, because `9` divides it. The number `1` is square-free.

<figure data-figure="question"></figure>

A subset is picked by position. Two subsets are different when they use different positions, even if their values match. The product of a single value is the value itself.

The count can be large, so return it modulo `1000000007`.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 30`
