You are given a list of integers `nums`. Choose three positions `i`, `j`, `k` where `i` comes before `j`, and `j` comes before `k`, and the values climb strictly: `nums[i]` is below `nums[j]`, which is below `nums[k]`. Score that choice as `nums[i]` minus `nums[j]` plus `nums[k]`.

Report the highest score any such choice reaches. At least one valid choice is always present.

## Constraints

- `3 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
