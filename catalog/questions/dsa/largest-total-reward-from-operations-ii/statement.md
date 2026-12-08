You have a list of reward values, `reward_values`. Your total starts at 0, and no reward has been taken yet.

In one move, pick a reward you have not taken yet. You may take it only when its value is greater than your current total. If you take it, add its value to your total and mark it as taken. If its value is not greater than your total, you cannot take it.

You may make moves as many times as you like, in any order. Return the largest total you can finish with.

## Constraints

- `1 <= reward_values.length <= 5 * 10^4`
- `1 <= reward_values[i] <= 5 * 10^4`
