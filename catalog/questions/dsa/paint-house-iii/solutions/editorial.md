## Enumerate every painting

The cheapest colour for a house can give the row the wrong number of neighborhoods. In the fourth example, the cheapest colours give 1, 2, 1, 3. That is four neighborhoods, and we need three.

So no colour is safe to pick by its price alone. The simple fix is to try every colour for every unpainted house. Carry the total paid and the number of neighborhoods along the row. The number goes up by one when a house's colour differs from the one before it.

Step through the picture. Each step finishes one row of houses, at the right. A row with the wrong count is crossed out.

<figure data-figure="every-painting"></figure>

Nothing is missed, because every painting is there. But each unpainted house multiplies the paintings by `n`. That is O(n^m) time, and 100 houses in 20 colours would never finish. The space is O(m), for one call per house.

Look at the two orange boxes in the last step. They hold different paintings of the same houses, with the same last colour and the same count. The prices ahead are the same for both. So the one that has paid 7 can never beat the one that has paid 4.

## Table of cheapest costs by last colour and run count

The next house needs to know only two things about the houses before it. One is the colour of the last house. The other is how many neighborhoods there are so far. Among paintings that agree on both, only the cheapest can win.

So go along the row and keep one number for each pair: the least total that ends in colour `c` with exactly `k` neighborhoods. There are two ways to reach that pair with a new house:

- **Join.** The house before also has colour `c`. The count was already `k`.
- **Start.** The house before has another colour. The count was `k - 1`, and this house adds one.

Take the cheaper way and add this house's price. A house that already has a colour adds 0, and no other colour is allowed for it.

The picture below runs this on the fourth example. Blue is the total to join, and orange is the cheapest total to start after. The crossed-out box has the new house's own colour, so nothing can start after it. Watch house 2: joining wins in colour 2, and starting wins in colour 3.

<figure data-figure="extend"></figure>

The answer is the least total with exactly `target` neighborhoods once every house is done. If they are all still `∞`, no painting works and the answer is -1.

This is dynamic programming: each total is built from smaller answers that are already final.

### Two totals per count are enough

To start in colour `c`, we want the cheapest total in any other colour. Scanning all `n` colours each time is wasted work, because the winner is almost always the same: the cheapest total for that count. The only colour that can't use it is its own. That one uses the second cheapest.

You can see it in the picture for house 2 with three neighborhoods. Colours 1 and 3 both start after colour 2, at 1. Colour 2 can't, so it starts after colour 3, at 6.

### Why nothing is missed

Take the best painting for some pair, and remove its last house. What is left must be the cheapest for its own pair. If a cheaper one existed, we could swap it in and save money. So the two ways above always include the best one.

Three near misses break it:

- **Charging painted houses.** For one house already in colour 2, at a price of 1, that returns 1. The answer is 0.
- **Accepting fewer neighborhoods.** With two free houses, prices `[1, 9]` each and a target of 2, it returns 2. That row has one neighborhood. The answer is 10.
- **Starting after the same colour.** On those same two houses, colour 1 would "start" after colour 1. That also gives 2.

### Cost

For each house and each count, we scan the colours a fixed number of times. That is O(m × target × n) time, about 200,000 updates at the largest size. We keep the totals of two houses, so the space is O(n × target).
