You choose the size of an array at each time `t`, from `0` to `n - 1`. At time `t` it must hold `nums[t]` elements, so its size must be at least `nums[t]`. The space wasted at time `t` is the size minus `nums[t]`.

The size stays the same until you resize. You may resize at most `k` times, and each resize sets any size you like, larger or smaller. The starting size is also yours to choose, and it does not count as a resize.

<figure data-figure="question"></figure>

Return the least total space wasted over all the times.

## Constraints

- `1 <= nums.length <= 200`
- `1 <= nums[i] <= 10^6`
- `0 <= k <= nums.length - 1`
