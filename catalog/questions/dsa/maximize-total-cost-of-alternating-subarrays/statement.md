You are given an array of integers `nums`. Split it into one or more pieces. Each piece is a run of neighbouring elements, and every element belongs to exactly one piece.

The cost of a piece adds its elements with alternating signs. The piece's first element counts with a plus, the next with a minus, the next with a plus, and so on. So a piece from index `l` to index `r` costs `nums[l] - nums[l+1] + nums[l+2] - ...`, up to `nums[r]`. The signs start again with a plus in every piece.

<figure data-figure="question"></figure>

Return the largest total cost of all the pieces, over every way to split the array. Keeping the whole array as one piece is allowed.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
