Two baskets each hold `n` fruits. Fruit `i` in basket 1 costs `basket1[i]`, and fruit `j` in basket 2 costs `basket2[j]`. Two baskets count as equal when, after sorting each one by cost, they hold exactly the same costs.

You may swap any fruit in basket 1 with any fruit in basket 2, as many times as you like. A swap costs the smaller of the two fruit costs.

Return the least total cost that makes the two baskets equal, or `-1` if it cannot be done.

## Constraints

- `basket1.length == basket2.length`
- `1 <= basket1.length <= 10^5`
- `1 <= basket1[i], basket2[i] <= 10^9`
