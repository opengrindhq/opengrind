You get a list of whole numbers, `nums`, and two more numbers, `k` and `num_operations`.

One operation picks an element and adds an integer from `-k` to `k` to it, both ends included. Adding 0 is allowed. You must do exactly `num_operations` operations, each on a different index.

The frequency of a value is how many elements equal it. Return the highest frequency any value can have after all the operations.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `0 <= k <= 10^9`
- `0 <= num_operations <= nums.length`
