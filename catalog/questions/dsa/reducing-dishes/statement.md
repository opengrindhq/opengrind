A cook prepares a meal consisting of some selection of dishes chosen from a menu. Each dish has an integer rating `satisfaction[i]`.

Preparing each chosen dish takes 1 unit of time. If `k` dishes are prepared, they are served one by one at times `1, 2, ..., k`. The value contributed by a dish served at time `t` equals `t * satisfaction[i]`. The meal's total score is the sum of these contributions across all prepared dishes.

Dishes may be cooked in any order, and any number of dishes may be skipped entirely.

Return the maximum possible total score.

## Constraints

- `1 <= satisfaction.length <= 500`
- `-1000 <= satisfaction[i] <= 1000`
