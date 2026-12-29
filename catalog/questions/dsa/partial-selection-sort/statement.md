You are given a list of integers `nums` and an integer `passes`. Rearrange the list in passes, and stop after exactly `passes` of them, even if the list isn't in order yet.

<figure data-figure="question"></figure>

Pass 1 finds the smallest value in the whole list and swaps it with the value at position 0. Pass 2 finds the smallest value from position 1 onward and swaps it with the value at position 1. In general, pass `k` looks from position `k - 1` onward and fills position `k - 1`.

If the smallest value appears more than once in the part being looked at, take the leftmost one. If it is already in the position being filled, nothing moves, and the pass still counts.

Return the list as it stands after the last pass. With `passes = 0`, that is the list as given. Do not change `nums` itself.

## Constraints

- `1 <= nums.length <= 2000`
- `-10^9 <= nums[i] <= 10^9`
- `0 <= passes <= nums.length`
