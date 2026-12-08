A row of `nums` holds integers. A subarray is any run of neighbouring values in the row. You are also given two lengths, `l` and `r`. Only subarrays whose length is at least `l` and at most `r` count.

Among those subarrays, keep the ones whose sum is greater than 0. Return the smallest of those sums. If no subarray of an allowed length has a sum above 0, return -1.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= l <= r <= nums.length`
- `-1000 <= nums[i] <= 1000`
