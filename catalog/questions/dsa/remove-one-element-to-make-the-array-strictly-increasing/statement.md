You are given a list `nums` of positive integers. A list is strictly increasing when each number is bigger than the one before it. Two equal neighbours are not allowed.

Decide whether you can delete exactly one number from `nums` so that the list left behind is strictly increasing. The other numbers keep their order.

<figure data-figure="question"></figure>

- If `nums` is already strictly increasing, the answer is `true`: delete any number and the rest still is.
- A list of one number counts as strictly increasing.

Return `true` if such a deletion exists, and `false` otherwise.

## Constraints

- 2 <= nums.length <= 1000
- 1 <= nums[i] <= 1000
