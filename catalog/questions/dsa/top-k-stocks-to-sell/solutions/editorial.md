## Ordered counts of current prices

Prices are zero or more, so a query sells the `k` highest. Finding them once is easy. The hard part is that prices keep changing between queries.

The simplest version keeps one price for each stock. Each query sorts all the prices and adds up the first `k`. That is correct, but it starts from nothing every time. With 50,000 stocks and 50,000 queries, it reads 2.5 billion prices, and sorting costs more on top.

### Keep the prices in order

An update changes one stock. All the other prices are still in order from before. So keep them sorted between calls, and fix only the part that changed.

The tempting way is one sorted row that every update adds its price to. The picture below runs that on `price-overwritten`, where one stock is set twice.

<figure data-figure="stale-price"></figure>

The row can't tell that 50 is out of date. So the board needs a second record: the current price of each stock, in a hash map. That map says which price to take out.

Two stocks can share a price, so taking one out must not lose the other. Store each price once, with a count of the stocks that hold it. An update then has two parts:

1. If the stock had a price, lower the count there by one. If the count reaches zero, remove that price.
2. Raise the count at the new price by one, adding the price if it isn't there.

The picture below shows the counts before and after each call. Watch the two updates that leave price 20: only the second one removes it.

<figure data-figure="moves"></figure>

A structure that keeps its keys in order, each with a value, is called a sorted map. C++ has `map` and Java has `TreeMap`. Python and JavaScript have no built-in one, so those versions keep a hash map of counts beside a sorted list of the prices.

### Answer a query

Start at the highest price. Sell every stock there, or as many as `k` still allows. Then go to the next price down. Stop when `k` stocks are sold or no prices are left.

The picture below opens up the query from the same example.

<figure data-figure="sell"></figure>

At 50 there are two stocks and only one sale left. So we take the smaller of the two numbers.

### Why it is correct

After every update, the counts hold each stock exactly once, at its current price. A query sells from the highest price down, so no unsold stock costs more than a sold one. Swapping one in can't raise the total. Stocks at the same price add the same amount, so it doesn't matter which one is sold.

Removing a price as soon as one stock leaves it breaks this. In `shared-price-moved`, two stocks cost 5 and one moves to 1. The other must still count, so `query(2)` is 6, not 1.

### Cost

Every price in the map has at least one stock. So a query reads at most `k` prices, and takes O(k) time.

An update changes at most two prices. For n stocks, that is O(log n) in a sorted map. With a sorted list, finding the place is O(log n), but making room can shift up to n prices. That shift is one fast copy in memory, and it stays within the limit here.

Each stock is stored once and adds at most one price, so space is O(n). The total can reach 1,000 × 10^9 = 10^12, so add it up in 64 bits.
