You are given a list of whole numbers, `nums`. In one step, you choose two equal values and remove both of them from the list. They form one pair. The two values can stand anywhere in the list.

Repeat this step until no two equal values are left.

<figure data-figure="question"></figure>

Return a list of two numbers, `[pairs, leftover]`. Here `pairs` is the number of pairs formed, and `leftover` is the number of values still in the list. Either one can be `0`.

## Constraints

- `1 <= nums.length <= 100`
- `0 <= nums[i] <= 100`
