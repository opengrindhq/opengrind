You get a list of whole numbers `nums` and a starting number `original`.

Repeat this step: if the current value is in `nums`, double it. If it is not, stop. Each doubling starts from the new value, so one value can lead to the next as long as the list keeps containing it.

Return the value you stop at.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i], original <= 1000`
