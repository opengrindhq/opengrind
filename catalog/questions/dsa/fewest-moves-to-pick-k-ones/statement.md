Take a row of `n` cells, `nums`, where each cell holds `0` or `1`. Two more inputs follow: `k`, a whole number of at least 1, and `max_changes`, a count of at least 0.

Alice picks a starting index `alice` between `0` and `n - 1` and stands there. If `nums[alice]` is `1`, she takes that one at once, and the cell becomes `0`. Taking it is free: no move is charged.

After that, Alice makes moves. Each move is one of these two kinds:

- Create: choose an index `j` other than `alice` where `nums[j]` is `0`, and set `nums[j]` to `1`. Creating is allowed at most `max_changes` times in total.
- Slide: choose two neighbouring indices `x` and `y` where `nums[x]` is `1` and `nums[y]` is `0`. Move the one from `x` to `y`, so `nums[x]` becomes `0` and `nums[y]` becomes `1`. If `y` is `alice`, she takes that one at once, and `nums[alice]` goes back to `0`.

Return the fewest moves Alice needs to take exactly `k` ones.

## Constraints

- `2 <= n <= 10^5`
- `0 <= nums[i] <= 1`
- `1 <= k <= 10^5`
- `0 <= max_changes <= 10^5`
- `max_changes + sum(nums) >= k`
- If `k` is larger than `sum(nums)`, then `nums` contains at least one `0`.
