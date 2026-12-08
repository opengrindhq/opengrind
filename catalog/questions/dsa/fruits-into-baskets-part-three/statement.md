You get two arrays, `fruits` and `baskets`, of the same length `n`. `fruits[i]` is the amount of the i-th fruit type, and `baskets[j]` is the capacity of the j-th basket.

Go through the fruit types from left to right. Each fruit type goes into the leftmost basket that is still free and can hold at least that amount. Each basket holds one fruit type only. A fruit type that fits in no free basket stays unplaced.

Return how many fruit types stay unplaced.

## Constraints

- `n == fruits.length == baskets.length`
- `1 <= n <= 10^5`
- `1 <= fruits[i], baskets[j] <= 10^9`
