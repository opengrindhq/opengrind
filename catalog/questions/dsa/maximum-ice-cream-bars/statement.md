A shop sells ice cream bars. Bar `i` costs `costs[i]` coins, and a buyer has `coins` coins to spend.

The buyer may choose any of the bars, in any order. Each bar can be bought once.

<figure data-figure="question"></figure>

Return the largest number of bars the buyer can buy. If the coins don't cover any bar, return `0`.

Solve it with a counting sort: count how many bars cost each price. The running time should grow with the number of bars plus the highest price.

## Constraints

- `1 <= costs.length <= 10^5`
- `1 <= costs[i] <= 10^5`
- `1 <= coins <= 10^8`
