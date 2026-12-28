## Apply every query as written

One query is easy to run. The trouble is how many values it can reach. A query with step 1 can touch the whole list, and there can be 10,000 of them.

Start by doing exactly what the question says: land on `l`, multiply, jump `k` further, stop after `r`. The picture below runs four queries. Compare how many blue cells each one writes.

<figure data-figure="every-write"></figure>

The loop has to run while `idx <= r`, because `r` itself can be reached. On the test `single-hit-trap`, a query starts and ends at index 1. A loop with `idx < r` never multiplies it.

A query writes about `n / k` values. That is cheap for a big step. For step 1 it is up to 10,000 writes, so 10,000 such queries make 100 million. In the worst case this is O(n × q) time, with O(n) space for the values.

## One pass for each step size

Order doesn't matter here: multiplying by 3 and then 5 gives the same as 5 and then 3. So we can collect all the queries with the same step and apply them together.

Fix one step `k`. Jumping by `k` splits the list into separate **chains** of indices. With step 2 they are 0, 2, 4, 6 and 1, 3, 5, 7. A query multiplies an unbroken stretch of one chain by the same factor. So we only need to write where the factor begins and where it stops.

Stopping it means undoing a multiplication by `v`. We can't divide, because the values are remainders modulo 1000000007. Instead we multiply by the **modular inverse** of `v`, the number that gives 1 when multiplied by `v` modulo 1000000007. That modulus is prime, so the inverse is `v` raised to the power 1000000005.

The picture below writes three queries of step 2 this way. The long numbers are the inverses.

<figure data-figure="two-writes"></figure>

Now walk the list once. The factor at index `i` is the factor at `i - k` times the change written at `i`. This is a **difference array** and its running total, with products in place of sums and one running product per chain. Check each factor against the ×s above it.

<figure data-figure="carry"></figure>

### Why it's correct

Along its chain, a query's factor enters at its first value and is carried to every later one. It is undone one jump past its last value. So each value gets exactly the factors of the queries that land on it.

The undo belongs one jump after the last landing, at `last + k`. It isn't always `r + 1`, which can be on another chain. On the test `stops-mid-chain`, the query from 0 to 2 would put its undo at 3 instead of 4.

### Cost

Each step size costs a pass of `n`, however many queries share it. Each query adds two writes and one inverse, about 30 squarings. With `d` different steps this is O(n × d + q) time and O(n + q) space. If thousands of queries all have different steps, that is again up to 100 million.

## Split by step size

The two approaches are slow on opposite inputs. Applying a query directly is slow when its step is small. A shared pass is wasted when only a few queries share it. So share passes only among the small steps: there are few of them, so there are few passes.

So set a limit. Queries with a step below it wait for the pass of their step size. All others are applied at once. The picture below sends the first picture's four queries down the two routes. The code's pass keeps one list, `mult`, and carries the factors inside it.

<figure data-figure="two-routes"></figure>

The values match the last line of the first picture.

### Where to put the limit

With limit `B`, there are fewer than `B` passes. Each sweeps the list about three times: fill it with 1s, carry the factors, multiply the values. That is about `3 × B × n` work. A query applied at once writes at most about `n / B` values, so all of them write `q × n / B`.

One cost grows with `B` and the other shrinks. The grid below adds them up for the largest input.

<figure data-figure="balance"></figure>

They are equal when `B` is the square root of `q / 3`, which is what the code uses, plus 1. Splitting work at a square root like this is called **square root decomposition**.

### Cost

Both parts take about `n × √q` steps, so the time is O(n × √q). That is about 3.5 million writes, where the first approach could need 100 million. The waiting queries and the factors take O(n + q) space.
