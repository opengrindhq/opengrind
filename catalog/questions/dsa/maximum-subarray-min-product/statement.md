A **subarray** is one or more neighbouring values of an array. Its **min-product** is its smallest value times the sum of all its values.

You are given an array of positive integers, `nums`. Values may repeat. Find the largest min-product of any subarray.

The answer can be very large, so return its remainder after dividing by `10^9 + 7`. Compare the full products first, and take the remainder only of the largest one.

In the picture, which subarray would you choose?

<figure data-figure="question"></figure>

In every test, the largest min-product, before the remainder, fits in a signed 64-bit integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^7`
