A shop sells ice cream bars. Bar `i` costs `costs[i]` coins. A buyer has `coins` coins and wants to buy as many bars as possible. Each bar can be bought once, and the buyer may buy the bars in any order.

Return the largest number of bars the buyer can buy.

Solve it with a counting sort: count how many bars cost each price, then work through the prices in order. Your solution should run in time that grows with the number of bars plus the highest price.

## Constraints

- `1 <= costs.length <= 10^5`
- `1 <= costs[i] <= 10^5`
- `1 <= coins <= 10^8`
