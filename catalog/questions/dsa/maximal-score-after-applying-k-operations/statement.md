You are given a list of positive integers `nums` and an integer `k`. Your score starts at 0, and you make exactly `k` moves.

In each move:

1. Pick any index of the list.
2. Add the number at that index to your score.
3. Replace that number with a third of it, rounded up. So 8 becomes 3, and 1 stays 1.

You may pick the same index again in a later move. It then scores the number it holds now.

<figure data-figure="question"></figure>

Return the highest score you can reach after exactly `k` moves.

## Constraints

- `1 <= nums.length, k <= 10^5`
- `1 <= nums[i] <= 10^9`
- The score can be larger than a 32-bit integer holds.
