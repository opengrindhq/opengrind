You get an array of positive integers `nums`. Joining two numbers means writing their digits one after another. For example, joining 15 and 49 gives 1549.

Start with a total of 0. Repeat the following until `nums` is empty:

- If `nums` has at least two numbers, join the first number and the last number, with the first number's digits in front. Add the joined value to the total, and remove both numbers from `nums`.
- If only one number is left, add its value to the total and remove it.

<figure data-figure="question"></figure>

Return the final total. It can be larger than a 32-bit integer.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 10^4`
