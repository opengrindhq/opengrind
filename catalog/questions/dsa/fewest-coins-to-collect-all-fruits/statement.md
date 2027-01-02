A shop sells `n` fruits, numbered from 1 to `n`. The list `prices` holds their prices in coins: fruit number `i` costs `prices[i - 1]`.

Buying fruit number `i` also gives you the next `i` fruits for free, or all the rest when fewer than `i` are left. So buying fruit 2 brings fruits 3 and 4 with it.

A fruit you got for free brings nothing with it. You may still buy it at its price, and then it brings its own free fruits.

<figure data-figure="question"></figure>

Return the fewest coins needed to own all `n` fruits.

## Constraints

- `1 <= prices.length <= 1000`
- `1 <= prices[i] <= 10^5`
