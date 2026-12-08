You have a list of whole numbers `nums` and a number `k`. Do this exactly `k` times, one round after another:

1. Choose one number `m` in the list and take it out.
2. Add `m` to your score.
3. Put `m + 1` back into the list.

Return the highest score you can reach after exactly `k` rounds.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
- `1 <= k <= 100`
