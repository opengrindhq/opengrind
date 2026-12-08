Given an array of integers `nums`, you may repeat this operation any number of times: pick three neighbouring elements that form an arithmetic progression, meaning the middle one is exactly halfway between the other two, and delete all three. The elements on either side then become neighbours.

Return the smallest length the array can be left with, over all sequences of operations.

## Constraints

- `1 <= nums.length <= 100`
- `-10^4 <= nums[i] <= 10^4`
