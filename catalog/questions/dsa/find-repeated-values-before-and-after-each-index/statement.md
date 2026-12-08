Given a list of integers `nums`, build two binary strings, each with one character per position of `nums`.

In the first string, position `i` is `1` if the value `nums[i]` appears somewhere after index `i`, and `0` otherwise.

In the second string, position `i` is `1` if the value `nums[i]` appears somewhere before index `i`, and `0` otherwise.

Return a list holding the first string, then the second.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
