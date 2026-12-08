You are given an array `nums` of whole numbers, indexed from `0`.

For three indices `i`, `j` and `k`, the triple value is `(nums[i] | nums[j]) & nums[k]`, where `|` is bitwise OR and `&` is bitwise AND. Each index runs from `0` to `nums.length - 1`. The three indices may repeat.

Take the value of every possible triple `(i, j, k)` and combine all of those values with bitwise XOR. Return the combined result.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
