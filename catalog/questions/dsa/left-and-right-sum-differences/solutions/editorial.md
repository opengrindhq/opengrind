## Running sum and total difference

At each index `i`, the array is divided into three disjoint segments:
1. The elements strictly to the left of index `i`, with sum `leftSum[i]`.
2. The current element `nums[i]`.
3. The elements strictly to the right of index `i`, with sum `rightSum[i]`.

Because `leftSum[i] + nums[i] + rightSum[i] = total`, we do not need to calculate right sums in a separate pass. Given the array total:
`rightSum[i] = total - leftSum[i] - nums[i]`

We start with `leftSum = 0` and iterate through `nums`. At each element, calculate `rightSum`, append `|leftSum - rightSum|` to the result, and then add `nums[i]` to `leftSum`.

### Walkthrough on `nums = [2, 5, 1, 6]`

The total sum of `nums` is `2 + 5 + 1 + 6 = 14`.

| Index `i` | Value `nums[i]` | `leftSum` | `rightSum = 14 - leftSum - nums[i]` | Absolute difference | Updated `leftSum` |
|---|---|---|---|---|---|
| 0 | 2 | 0 | `14 - 0 - 2 = 12` | `abs(0 - 12) = 12` | `0 + 2 = 2` |
| 1 | 5 | 2 | `14 - 2 - 5 = 7` | `abs(2 - 7) = 5` | `2 + 5 = 7` |
| 2 | 1 | 7 | `14 - 7 - 1 = 6` | `abs(7 - 6) = 1` | `7 + 1 = 8` |
| 3 | 6 | 8 | `14 - 8 - 6 = 0` | `abs(8 - 0) = 8` | `8 + 6 = 14` |

The returned array is `[12, 5, 1, 8]`.

### Complexity

- **Time:** `O(n)` where `n` is the length of `nums`, from one pass to sum the array and one pass to compute differences.
- **Space:** `O(1)` auxiliary space beyond the output array.
