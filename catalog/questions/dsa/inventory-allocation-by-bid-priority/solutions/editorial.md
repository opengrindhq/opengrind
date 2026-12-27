## Deal the units in rounds

A high bid beats a low one, so most of the order is easy. The hard part is a tie. Customers with the same bid must share, and the stock may run out while they do.

Start with the easy part. Sort the customers by bid, highest first. Then serve one bid at a time, and pass on whatever is left. The picture below does this on the first example. Watch the 6 units run out part of the way through bid 3.

<figure data-figure="by-bid"></figure>

Now look inside one bid. The statement tells us how to share: hand one unit to each customer still waiting, in index order, then go round again. The picture below does that on the last example, where customers 0, 2 and 3 all bid 7. Customer 1 bids less, so they come later. Watch the last round, which can't finish.

<figure data-figure="rounds"></figure>

A customer is short when they hold less than they asked for. This is correct, because it does exactly what the statement says.

But it hands out units one by one. The stock can be a billion, and the requests can add up to a billion too. The time is O(n log n + stock), and the space is O(n).

## Count the full rounds

A bid that asks for no more than what's left needs no rounds at all. Take its whole demand off the stock and move on. Only a bid that asks for more has to share.

For that bid, look at the rounds again. After 2 full rounds, a customer holds 2 units, or their whole request if it was smaller. So we can work out what everyone holds without dealing a single unit.

For any number of rounds, that is `min(requests[i], rounds)` for each customer. Adding these up gives the units those rounds need. So the question becomes: how many full rounds can the stock pay for?

More rounds never need fewer units. If 3 rounds cost too much, so do 4 and 5. If 1 round fits, 0 is not the most we can pay for. So one sum in the middle settles every count on one side of it. Halving the possible answers like this is called binary search on the answer.

The picture below runs it on the same three customers, who ask for 3, 1 and 5 units. The blue boxes are the units that `mid` rounds need.

<figure data-figure="count-rounds"></figure>

### The round that can't finish

The full rounds may leave a few units over. They can't pay for another full round, so there are fewer of them than customers still waiting. Each goes to the next waiting customer in index order, just as in the last round above.

<figure data-figure="last-units"></figure>

That last unit matters. Customer 0 asked for 3, and the full rounds give only 2. Without the extra unit, the answer would wrongly be `[0, 3]`.

### Why this matches the rounds

The full rounds give each customer the same units as dealing them would. The extra units go to the same customers, in the same order. So everyone ends with the same amount, and the same people are short.

Once the stock is empty, every later bid can pay for 0 rounds and has no extra units. Everyone there who asked for a unit is short. A customer who asked for 0 is not. Customer 1 in the last example is one: they asked for nothing, so they miss nothing.

Bids are served from high to low, so the short customers are found in that order. Sort their indices before returning them.

### Cost

Sorting takes O(n log n). Each sum reads the customers of one bid, and the search needs about log m sums, where `m` is the largest request. With requests up to 10,000 that is at most 14. All the bids together cost O(n log n + n log m) time. The sorted order and the answer take O(n) space.
