Each player has a final score, listed in the points array. The values array is a pool of reward items. Each entry is one item, so a value can appear several times.

Give each player one reward value so that these rules hold:
- Players with the same score get the same value.
- A higher score gets a strictly greater value than a lower score.
- Each value is given out no more times than it appears in the pool.
- Each score gets the smallest value the rules allow.

Return the reward value for each player, in the same order as the points array. If no assignment satisfies the rules, return an empty list.

## Constraints

- `1 <= points.length <= 10^5`
- `0 <= points[i] <= 10^9`
- `1 <= values.length <= 10^5`
- `0 <= values[i] <= 10^9`
