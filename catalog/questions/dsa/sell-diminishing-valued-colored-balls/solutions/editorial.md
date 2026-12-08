## Sell the most valuable ball, one at a time

Every sale is worth the highest count on offer, so the greedy plan is to take the largest count, earn it, and put back that count minus one. A max-heap does this in O(log m) per sale, where m is the number of colours. The total is correct, but it does one heap step for every ball sold. The orders can be a billion, so this is too slow.

## Search for the cut-off price, then add up

Think of every ball as priced by the count it had when sold. A colour holding 4 balls offers the prices 4, 3, 2 and 1. The orders take the largest prices from all colours together. So there is one price `t` where the sales are everything above `t`, and some of the sales at `t` itself.

The number of balls priced above `t` falls as `t` rises. Binary search finds the smallest `t` with at most `orders` balls above it. Every ball above `t` is sold. The rest, `orders` minus that count, sell at `t`.

Take `inventory = [4, 1, 6]` and `orders = 5`. Above 3 there are 4 balls: the price 4 from the first colour, and the prices 6, 5 and 4 from the third. That is at most 5, so the cut-off is not higher. Above 2 there are 6 balls, which is too many. So `t = 3`. The four balls above it are worth 4 + 6 + 5 + 4 = 19, and the fifth sale is at price 3, for 22 in all.

The prices above `t` in one colour form an arithmetic series from `t + 1` to its count, which sums to (first + last) times the number of terms, divided by two. The search takes O(log(max count)) steps, each a binary search over the sorted counts. The whole method is O(m log m) time and O(m) space.
