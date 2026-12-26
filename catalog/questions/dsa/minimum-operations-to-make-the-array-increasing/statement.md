You are given an array of positive integers `nums`, indexed from 0.

One operation adds 1 to one element. You may apply as many operations as you need, to any elements. Elements can't be lowered or moved.

<figure data-figure="question"></figure>

Return the fewest operations that make the array strictly increasing, meaning every element is smaller than the element after it. An array with one element is already strictly increasing.

## Constraints

- `1 <= nums.length <= 5000`
- `1 <= nums[i] <= 10^4`
