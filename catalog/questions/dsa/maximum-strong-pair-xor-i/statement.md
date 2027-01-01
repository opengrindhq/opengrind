Two numbers `x` and `y` are a **close pair** when their difference, the larger minus the smaller, is at most the smaller of the two. Every number is a close pair with itself.

You are given an array of integers `nums`, which may hold repeated values. Look at every close pair that can be made from its numbers, and take the bitwise XOR of each.

Return the largest of these XORs. A number XOR itself is 0, so the answer is never less than 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 50`
- `1 <= nums[i] <= 100`
