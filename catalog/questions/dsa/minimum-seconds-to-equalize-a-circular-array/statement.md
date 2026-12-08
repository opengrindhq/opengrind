Imagine `n` slots arranged in a circle, numbered from `0` to `n - 1`. Slot `i` holds `nums[i]`. Slot `0` and slot `n - 1` are neighbours, just as every other pair of slots that sit next to each other.

Every second, all slots update at the same time. Each slot picks its new value from three choices: its own current value, the value in the slot to its left, or the value in the slot to its right. Every choice is read from the values before that second, not the new ones.

Return the fewest seconds needed until every slot holds the same value. If the slots already match, return `0`.

## Constraints

- `1 <= n == nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
