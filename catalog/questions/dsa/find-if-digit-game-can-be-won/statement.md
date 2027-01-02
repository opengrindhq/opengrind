Alice and Bob play a game with a list of positive whole numbers, `nums`. Every number has one digit or two.

Alice takes either **all** the one-digit numbers or **all** the two-digit numbers. Bob gets every number that is left. Alice wins if the sum of her numbers is **strictly greater** than the sum of Bob's.

Return `true` if Alice can win, and `false` otherwise. Numbers may repeat. If one side has no numbers, its sum is 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 99`
