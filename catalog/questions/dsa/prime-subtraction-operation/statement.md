You are given a list of positive integers `nums`. Values may repeat.

In one operation, pick an index `i` you have not picked before and a prime `p` strictly less than `nums[i]`. Then replace `nums[i]` with `nums[i] - p`. You may do this for any number of indices, or for none.

Return `true` if you can make `nums` strictly increasing, and `false` if you can't. Strictly increasing means that each number is larger than the one before it. A list with one number always is.

A prime is an integer above 1 that only 1 and itself divide evenly. So 2 is the smallest prime, and 1 is not a prime.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 1000`
