You are given an array of integers `nums`. Values may repeat. You may put its values in any order, or keep the order you have.

Then add the values up from left to right. The running total at a position is the sum of the value there and every value before it. The score of the order is how many of its running totals are positive. A running total of zero doesn't count.

The picture below shows the first example in the order given.

<figure data-figure="question"></figure>

Return the highest score any order can reach.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^6 <= nums[i] <= 10^6`
