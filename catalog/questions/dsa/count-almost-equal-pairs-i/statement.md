You are given a list `nums` of positive integers.

Two numbers `x` and `y` are called close when they are equal, or when one of them can be turned into the other by a single swap. A swap picks two digit positions of one number and exchanges the digits there. After a swap the result may begin with zeros, and it is read as a plain number, so the digits `03` count as the value 3.

Return how many pairs of indices `i < j` have `nums[i]` and `nums[j]` close.

## Constraints

- `2 <= nums.length <= 100`
- `1 <= nums[i] <= 10^6`
