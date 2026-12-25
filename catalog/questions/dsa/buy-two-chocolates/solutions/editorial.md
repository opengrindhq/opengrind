## Try every pair

The cheapest pair could sit anywhere on the shelf, and nothing marks which two chocolates are in it.

The simplest way is to add up every pair. Skip a pair that costs more than the money. Among the pairs that fit, keep the lowest cost. The answer is the money minus that cost. If no pair fits, the answer is all the money.

The picture below does this on the first example. Watch the lower row: four prices already make six costs.

<figure data-figure="every-pair"></figure>

The inner loop starts just after `i`, so no chocolate is paired with itself.

It is correct, because no pair is skipped. With 50 prices there are 1,225 pairs, which is quick here. But the work is O(n²) time: twice the prices means about four times the pairs. It takes O(1) space.

## One pass over the prices

Swapping one price of a pair for a lower one always cuts the cost, because the other price stays the same.

The picture below starts from any pair and makes one swap at a time. Watch which price is crossed out at each step.

<figure data-figure="swap-down"></figure>

Every pair can walk down this way until it holds the two smallest prices. So no pair costs less than they do. We don't need to compare pairs at all. We only need to find those two prices.

One pass finds them. Keep two slots: `first` for the smallest price so far, and `second` for the second smallest. Each new price has three cases:

- **Below `first`.** It takes `first`, and the old smallest moves to `second`.
- **Not below `first`, but below `second`.** It takes `second`.
- **Neither.** Skip it.

The picture below reads the first example. Watch the orange line, drawn at the price in `second`. A price must be below the line to get a slot.

<figure data-figure="keep-two"></figure>

After the pass, add the two slots and compare the cost with the money. One comparison is enough. If the cheapest pair doesn't fit, no other pair can.

The next picture shows that case on the second example. It also has two equal prices.

<figure data-figure="no-fit"></figure>

### Why nothing is lost

When a price is skipped or pushed out, the slots already hold two prices that are no higher. The slots never go up, so that price is never needed again. There are at least two chocolates, so both slots are filled by the end.

### The near-misses

- **Losing the old smallest.** On the first example, 2 takes `first` from 4. If 4 isn't moved to `second`, the slots hold 2 and 6, and the code returns 2. The answer is 4.
- **Trusting the list order.** On `prices = [9, 8, 1, 6]` with `money = 20`, the first two cost 17 and leave 3. But 1 and 6 cost 7 and leave 13.
- **Buying one chocolate twice.** On `prices = [5, 1]` with `money = 6`, counting the 1 twice leaves 4. There is only one chocolate at that price. The real pair costs 6 and leaves 0.

### Cost

Each price takes at most two comparisons, so this is O(n) time. For 50 prices, that is one pass instead of 1,225 pairs. Two slots are kept however long the list is, so it is O(1) space.
