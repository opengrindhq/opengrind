You are given an integer array `nums`. While more than two elements remain, do one removal. Each removal takes two elements in one of three ways:

- the first two elements,
- the last two elements,
- the first and the last element.

A removal scores the sum of the two elements it takes. Stop when one or two elements remain. What remains scores nothing.

<figure data-figure="question"></figure>

Return the highest total score you can get. If `nums` starts with two elements, no removal is done and the score is `0`. Elements can be negative, and so can the answer.

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
