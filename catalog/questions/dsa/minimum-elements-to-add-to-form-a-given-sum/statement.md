You are given an array `nums`, a bound `limit`, and a target `goal`. Every value in `nums` has an absolute value no larger than `limit`.

You may append new values to the array. Each new value must also have an absolute value no larger than `limit`.

Find the fewest new values you need to append so that the sum of the whole array equals `goal`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= limit <= 10^6`
- `-limit <= nums[i] <= limit`
- `-10^9 <= goal <= 10^9`
