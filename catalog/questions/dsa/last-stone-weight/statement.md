You have a pile of stones. `stones[i]` is the weight of one stone, and weights can repeat.

Each turn, take the two heaviest stones and smash them together:

- If they weigh the same, both are gone.
- If not, the lighter one is gone. The heavier one goes back on the pile, and its new weight is the difference between the two.

Keep taking turns until at most one stone is left. Return its weight, or 0 if no stone is left.

The picture below shows the stones of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= stones.length <= 30`
- `1 <= stones[i] <= 1000`
