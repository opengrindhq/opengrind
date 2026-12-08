## Greedy simulation

If `nums[0]` is `0`, the only window that can flip it is the one starting at index `0`. No later window reaches index `0`. Therefore, if `nums[0]` is `0`, flipping the window `[0, k - 1]` is mandatory. Once index `0` is resolved, the same logic holds for index `1`, then index `2`, all the way to `n - 1`.

Whenever the current value is `0`, invert the next `k` elements. If fewer than `k` elements remain, return `-1`.

Each flip touches `k` elements, leading to O(n * k) time and O(1) extra space.

## Sliding window flip parity

Instead of modifying `k` elements, track how many active flips cover the current index. A flip starting at index `i` affects indices `i` through `i + k - 1`.

Maintain the parity of active flips covering the current index in `active_flips`. When moving to index `i`:
1. If `i >= k`, expire any flip that started at `i - k`.
2. The current bit's effective state is `nums[i] ^ active_flips`.
3. If this state is `0`, a flip must begin at `i`. If `i + k > n`, return `-1`. Otherwise, record that a flip started at `i`, toggle `active_flips`, and increment the total operations.

Consider `nums = [1, 0, 0, 1]` with `k = 2`:

| Index | Value | Active flips | Effective bit | Action | Total flips |
|---|---|---|---|---|---|
| 0 | 1 | 0 | 1 | None | 0 |
| 1 | 0 | 0 | 0 | Flip [1, 2] | 1 |
| 2 | 0 | 1 | 1 | None | 1 |
| 3 | 1 | 0 (expired) | 1 | None | 1 |

Each index is visited once with constant-time operations: O(n) time and O(n) space.
