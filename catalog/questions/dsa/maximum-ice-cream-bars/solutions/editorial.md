## Sort the prices, buy cheapest first

Sort the prices from lowest to highest, then buy bars in that order while the coins last. Stop at the first bar that costs more than the coins left. Buying cheapest first gives the most bars for the money, because any set of bars can be swapped for cheaper ones of the same count without costing more.

The sort takes O(n log n) time and O(n) space. That is correct, but the statement asks for a counting sort, so this is the slower road.

## Count bars by price

Prices are at most 100,000, so the buyer can count bars by price instead of sorting them. Make an array with one slot per price and add one for each bar. Then go through the prices from 1 up. At a price with `c` bars, buy `min(c, coins // price)` of them and spend that many times the price. If the coins cannot cover all `c` bars, stop: every dearer price costs more still.

Here is the walk on the first example, `costs = [4, 9, 2, 6, 2]` with 12 coins. Prices with no bars are skipped.

| Price | Bars at this price | Affordable | Coins left | Bought so far |
|---|---|---|---|---|
| 2 | 2 | 2 | 8 | 2 |
| 4 | 1 | 1 | 4 | 3 |
| 6 | 1 | 0 | 4 | 3 |

At price 6 the buyer can afford none, so the loop stops with 3 bars bought.

The time is O(n + C), where C is the highest price, and the space is O(C). With these limits that is linear in the input and beats sorting.
