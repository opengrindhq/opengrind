You are given a list `prices` of length `n`. The fruits are numbered from 1 to `n`, and `prices[i]` is the cost of fruit number `i + 1`.

You want to own every fruit. You can buy any fruit at its price. Buying fruit number `f` also gives you the next `f` fruits for free: fruits `f + 1` up to `2 * f`, as far as they exist. A fruit that is already free for you can still be bought at its price, and then it gives its own reward.

Return the fewest coins needed to own all the fruits.

## Constraints

- `1 <= prices.length <= 1000`
- `1 <= prices[i] <= 10^5`
