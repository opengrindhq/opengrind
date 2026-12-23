You have a pile of stones. `stones[i]` is the weight of one stone, and weights can repeat.

Each turn, choose any two stones and smash them together:

- If they weigh the same, both are gone.
- If not, the lighter one is gone. The heavier one stays, and its new weight is the difference between the two.

Keep taking turns until at most one stone is left. Return the smallest weight that last stone can have, or 0 if you can end with no stone.

The picture below shows the stones of the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= stones.length <= 30`
- `1 <= stones[i] <= 100`
