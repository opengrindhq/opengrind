You get a list of integers, `nums`. Write the numbers in order with a `/` between each pair.

<figure data-figure="question"></figure>

You may add brackets anywhere to change the order in which the divisions happen. Every division is exact: `1/2` is `0.5`, not `0`. With no brackets, the divisions happen from left to right.

Choose the brackets that make the value as large as possible, and return that expression as a string.

- The string has no spaces.
- Leave out any brackets that don't change the order of the divisions.
- A list of one number returns just that number.

There is always exactly one best expression.

## Constraints

- `1 <= nums.length <= 10`
- `2 <= nums[i] <= 1000`
- Numbers may repeat.
