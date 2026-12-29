You are given an array of integers `nums`. You start at index 0 and must reach the last index.

From index `i` you may jump to any later index `j`. That jump scores `(j - i) * nums[i]`: the places it covers times the number at the index it leaves. Your total is the sum over all your jumps.

<figure data-figure="question"></figure>

Return the largest total you can have when you reach the last index. If the array has one number, you are already there and the total is 0.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
