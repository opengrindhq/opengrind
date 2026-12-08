Fruit grows at some spots on an infinite line. You get a list `fruits`, where `fruits[i] = [position, amount]` means `amount` fruits grow at `position`. The positions are whole numbers in increasing order, and no position repeats.

You start at `start_pos`. You can take at most `k` steps in total. Each step moves you one unit left or right, and you may change direction as often as you like. Every spot you reach gives you all of its fruit, and that fruit is gone once you have taken it.

Return the most fruit you can collect.

## Constraints

- `1 <= fruits.length <= 10^5`
- `fruits[i].length == 2`
- `0 <= start_pos, position <= 2 * 10^5`
- Positions are strictly increasing from one entry to the next
- `1 <= amount <= 10^4`
- `0 <= k <= 2 * 10^5`
