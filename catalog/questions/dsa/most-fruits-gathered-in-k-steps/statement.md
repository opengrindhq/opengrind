Fruit grows at some spots along a line. You get a list `fruits`, where `fruits[i] = [position, amount]` means `amount` fruits grow at `position`. The spots are listed from left to right, and no position repeats.

You start at `start_pos` and take at most `k` steps. Each step moves you one position left or right, and you may turn around as often as you like. You take all the fruit at every spot you reach, the start included. A spot gives its fruit only once.

<figure data-figure="question"></figure>

Return the most fruit you can take. If no spot is within reach, that is `0`.

## Constraints

- `1 <= fruits.length <= 10^5`
- `fruits[i].length == 2`
- `0 <= start_pos, position <= 2 * 10^5`
- Positions are strictly increasing from one entry to the next
- `1 <= amount <= 10^4`
- `0 <= k <= 2 * 10^5`
