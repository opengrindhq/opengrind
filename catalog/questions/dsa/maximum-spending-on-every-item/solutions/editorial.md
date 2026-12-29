## Sort every value, then multiply by the day

Every item gets bought, so the only choice is which value lands on which day. The shops seem to limit that choice, because you can take only the rightmost item left in each.

The simplest way is to try every allowed order and keep the largest total. Two shops of 3 items already allow 20 orders. The largest input has 100,000 items, so trying them all is out of reach. We need a reason to prefer one order.

A natural first plan is to empty one shop, then the next. The picture below runs it on Example 4. Watch day 4, where the value drops.

<figure data-figure="one-shop-first"></figure>

The day number says how many times a value is counted. The 10 was bought on day 3, so it is counted 3 times. The 3 comes right after it and is counted 4 times. The picture below trades those two days.

<figure data-figure="trade"></figure>

One extra 10 is counted in place of one 3, and nothing else changes. So a larger value just before a smaller one is always worth trading.

Is the trade always allowed? Yes. Within one shop, you buy from right to left, so the values never drop. A drop from one day to the next means the two items come from different shops. The picture below shows both shops on day 3, just before the trade. Neither item has to wait for the other.

<figure data-figure="neither-waits"></figure>

That gives the best order: the one with no drops. Buy every value from smallest to largest, whatever its shop. The picture below does that. Watch how each shop still empties from its right end.

<figure data-figure="smallest-first"></figure>

The code never has to track the shops. It puts all the values in one list, sorts it, and multiplies each value by its day. Choosing the smallest value left each day is a greedy method, and arguing by trades like this is called an exchange argument.

### Why it's correct

**The order is allowed.** Everything to the right of an item in its shop is no larger. So those items come earlier in the sorted order. If two are equal, take the right one first; the total is the same.

**No other order pays more.** Take any allowed order that has a drop. Trading the two days at the drop is allowed and raises the total. So an order with a drop is never the best, and every order without one pays the same total.

Three near misses:

- Emptying one shop at a time. With `values = [[5], [1]]` it returns 7, but the answer is 11.
- Buying the rightmost item of every shop, then the next item of every shop, and so on. With `values = [[9, 1], [8, 7]]` it buys 1, 7, 9, 8 and returns 74. The answer is 75, because the 8 should come before the 9.
- Counting days from 0. With `values = [[1]]` it returns 0, but the answer is 1.

### Cost

There are `m * n` values. Sorting them takes O(mn log(mn)) time, and the pass that adds up the total takes O(mn). The list takes O(mn) space.

The total can reach about `5 * 10^15`, so it needs a 64-bit integer. So does each day's product.
