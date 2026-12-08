You have several piles of candy. Pile `i` holds `candies[i]` candies. You may split any pile into smaller piles, as many as you like, but you may never merge two piles.

You must hand candy out to `k` children in equal amounts. Every child's share has to come from a single pile, and any leftover candy in a pile can stay unused.

Return the largest equal amount that can be handed to each child. If there is not enough candy to give every child at least one candy, return `0`.

## Constraints

- `1 <= candies.length <= 10^5`
- `1 <= candies[i] <= 10^7`
- `1 <= k <= 10^12`
