You receive a list `nums` of non-negative integers and a number `k`. For every bit index, count how many entries have that bit switched on. The answer's bit at that index is switched on exactly when the count reaches `k` or more.

Return the number that these answer bits form.

## Constraints

- `1 <= nums.length <= 50`
- `0 <= nums[i] < 2^31`
- `1 <= k <= nums.length`
