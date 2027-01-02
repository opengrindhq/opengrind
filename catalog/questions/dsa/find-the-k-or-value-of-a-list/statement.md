You are given a list `nums` of integers, none of them negative, and a number `k`. Build a new number, one binary digit at a time.

Write every number in binary. A digit's position is called a bit: bit 0 is the last digit, bit 1 the one before it, and so on. A number that is too short has a 0 there.

For each bit, count how many entries of `nums` have a 1 there. The new number has a 1 in that bit when the count is at least `k`, and a 0 when it isn't. A value that appears twice is counted twice.

<figure data-figure="question"></figure>

Return the new number. It is 0 when no bit reaches `k`.

## Constraints

- `1 <= nums.length <= 50`
- `0 <= nums[i] < 2^31`
- `1 <= k <= nums.length`
