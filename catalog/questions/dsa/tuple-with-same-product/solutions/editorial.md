## Try every four positions

Good tuples are easy to check and slow to find one by one. A list of 1,000 numbers can hold millions of them.

The simplest way is four nested loops, one position each for `a`, `b`, `c` and `d`. Skip any choice that uses a position twice. Count the rest when `a × b = c × d`.

The picture below shows what that finds in `nums = [1, 2, 3, 6]`. Only the pairs that multiply to 6 are drawn. Watch how many cells the same four numbers fill.

<figure data-figure="eight-orders"></figure>

It is correct, because no choice is skipped. But with 1,000 numbers there are a trillion choices. That is O(n⁴) time and O(1) space, which is far too slow.

All eight tuples came from one match: 1 × 6 = 2 × 3. We could have counted them without finding each one.

## Count pairs by product

A good tuple is two different pairs with the same product. So a pair doesn't need to know which pairs match it. It only matters how many share its product.

Say k pairs share one product. Any of the k can go first, and any of the other k − 1 second. Each pair can be written two ways round. So this product gives `4 × k × (k − 1)` tuples.

The picture below shows this for `[2, 3, 4, 6, 8, 12]`, where three pairs make 24.

<figure data-figure="three-pairs"></figure>

Now the work has two parts:

1. Multiply every pair once, and tally how many pairs give each product.
2. For each product in the tally, add `4 × k × (k − 1)` to the total.

The picture below runs both parts on `[1, 2, 3, 6]`. Watch 6 turn up a second time. In the second part, it is the only product that adds anything.

<figure data-figure="tally"></figure>

The tally finds a count by its product. A table that finds a value by its key like this is called a hash map.

### Why the count is right

Could two matching pairs share a number? No. If `x × y = x × z`, then `y = z`, so they are the same pair. Two different pairs with one product always use four different positions.

Every good tuple has one first pair and one second pair, so it is counted once, under their product.

### Two easy mistakes

- **Forgetting an order.** On `[2, 4, 8, 16]`, only 2 × 16 and 4 × 8 match. Counting that match once returns 1. Ordering the pairs but not the numbers inside them returns 2. The answer is 8.
- **Adding 8 for every product that repeats.** That is right for two pairs only. On `[1, 12, 2, 6, 3, 4]`, three pairs make 12, so that product gives 24 tuples. This mistake returns 24 in all, but the answer is 40.

### Cost

With n numbers there are `n × (n − 1) / 2` pairs, about 500,000 at the limit. Each pair costs one multiplication and one update of the tally, which takes constant time on average. The second part visits each product once. So this is O(n²) time.

Every pair may have its own product, so the tally takes O(n²) space.
