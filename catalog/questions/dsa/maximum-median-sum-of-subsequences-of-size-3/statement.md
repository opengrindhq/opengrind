You are given a list of integers called `nums`. Its size is a multiple of 3, and values can repeat.

Keep picking any three numbers still in the list, until the list is empty. They need not be next to each other. Each time, add the median of the three to your total, then remove all three. The median is the middle one when the three are put in order.

Return the largest total you can reach.

<figure data-figure="question"></figure>

## Constraints

- `3 <= nums.length <= 99999`
- `nums.length` is a multiple of 3
- `-10^9 <= nums[i] <= 10^9`
