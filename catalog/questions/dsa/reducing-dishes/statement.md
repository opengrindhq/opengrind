A cook has a menu of dishes. Dish `i` has a rating `satisfaction[i]`, an integer that can be negative.

The cook chooses which dishes to serve and in what order. Any dish can be skipped, even all of them. The chosen dishes are served one at a time, at times `1, 2, 3, ...`

A dish served at time `t` scores `t * satisfaction[i]`. The total score is the sum over the dishes served, or `0` if none are.

<figure data-figure="question"></figure>

Return the highest total score possible.

## Constraints

- `1 <= satisfaction.length <= 500`
- `-1000 <= satisfaction[i] <= 1000`
