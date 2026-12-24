You are given a list of integers `nums`. A value may appear more than once.

Build a class `Solution`:

- `Solution(nums)` stores the list.
- `pick(target)` returns a random index `i` where `nums[i] == target`. If several indices match, each must be equally likely.

Each call is a fresh random choice. Earlier answers don't affect it.

The picture shows the list and the calls of the first example.

<figure data-figure="question"></figure>

The answers are random, so yours may differ from the ones shown. The judge checks that every answer is an index of the target. Over many calls for one value, it also checks that each matching index comes back about equally often.

## Constraints

- `1 <= nums.length <= 2 * 10^4`
- `-2^31 <= nums[i] <= 2^31 - 1`
- `target` always appears in `nums`.
- `pick` is called at most `10^4` times.
