## Try every order as the last one

A cheap order can be a bad buy. It may stop early and leave dishes that cost a lot to serve.

So the first idea most people have goes wrong: buy the cheapest order for the first dish not yet served, and repeat. The picture below runs it on four dishes.

<figure data-figure="cheap-start"></figure>

It pays 5 when 4 was enough. We can't judge an order by its price alone. We need to know what the rest will cost.

Look at the other end instead. Some chosen order must serve the last dish. Fix that order, and see what is left.

<figure data-figure="last-order"></figure>

What is left is the same question on fewer dishes: serve everything before that order starts. So we answer the question for every prefix, meaning the first `k` dishes, from short to long. Call the answer `best[k]`. Serving nothing is free, so `best[0]` is 0.

For the prefix that ends at some dish, try each order `[L, R, C]` that serves this dish. With that order, the total is `best[L] + C`. The smallest total is the answer for the prefix. Reusing the answers to smaller questions like this is called dynamic programming.

The picture below fills one box per dish. Watch the numbers along each bar.

<figure data-figure="every-order"></figure>

It is correct, because every valid set has an order that serves the last dish, and we try them all. Its other orders must serve the first `L` dishes, which costs at least `best[L]`.

### Cost

Each of the `n` dishes checks all `m` orders, so this is O(n · m) time. With 100,000 of each, that is 10 billion checks, which is too slow. The boxes and the totals take O(n + m) space.

## Cheapest cover of each prefix with a heap

In the last picture, every bar repeats a single number. An order's total is `best[L] + C`, and neither part changes from one dish to the next. So work it out once, when we reach dish `L`, and keep it.

At each dish we then need the smallest total among the orders that serve it. A min-heap, a collection that always has its smallest item in front, gives us that. Store each order's total, with its last dish `R` beside it.

For each dish, from left to right:

1. Add every order that starts here, with total `best[L] + C`.
2. While the front ended before this dish, drop it.
3. The front's total is the answer for the dishes up to here.

The picture below runs this on the same example. Watch the order with total 8. It joins at dish 1 and waits behind the cheaper ones until they have all ended.

<figure data-figure="sweep"></figure>

The box under dish 2 holds 5, but the answer doesn't build on it. The 8 is the 3 under dish 0, plus 5. That is why we keep every box, not only the latest.

### Why the front is right

After the dropping stops, the front has started and has not ended, so it serves this dish. Every other order that serves this dish is in the heap too, because only ended orders are dropped. None of them has a smaller total than the front.

An ended order may wait behind the front for a while, as the one with total 4 does at dish 1. That does no harm, because we only read the front.

### What goes wrong

- **Dropping only one.** In the picture, two orders are dropped at dish 2. Drop only one at each dish and the code returns 5. The answer is 8. Use a loop, not an `if`.
- **Using the price as the key.** The heap must compare totals. By price alone, the first example returns 1, but the answer is 5.

### Cost

Each order joins the heap once and leaves at most once, at O(log m) each. Each dish reads the front once. That is O(n + m log m) time. The boxes, the lists of orders by first dish, and the heap take O(n + m) space.
