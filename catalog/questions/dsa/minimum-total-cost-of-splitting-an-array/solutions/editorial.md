## Try every way to cut

Every cut adds another `k`. But a cut can also separate equal values, so fewer of them count as repeats. Which cuts pay for themselves depends on all the others.

The simplest way is to try them all. Between two neighbours there is a cut or there isn't. For each way, count the repeated values in every piece, add the prices, and keep the smallest total.

The picture below does this for `nums = [2, 2, 3, 2]` with `k = 1`. Each total goes in the row of its last piece. Watch the bottom row fill.

<figure data-figure="every-cut"></figure>

It is correct, because no way is skipped. But `n` values have `n - 1` places to cut, and each place doubles the number of ways. That makes 2^(n - 1) ways, each taking up to O(n²) work to count its repeats. The time is O(2^n × n²), hopeless for 1000 values. The space is O(n) for the pieces of one way.

## Cheapest cost for each prefix, grown from every start

Look at the bottom row again. All its ways end in the same piece, so that piece adds the same price to each. The rest of the cost comes from the values before it. Only the cheapest cut of those values can win, and we need it just once.

So keep a list called `best`. `best[i]` is the cheapest cost of the first `i` values, and `best[0]` is 0. If the last piece runs from `start` to `end`, the total is `best[start] + k + repeated`. Here `repeated` is how many values in the piece appear in it more than once. Solving every beginning of the list this way is called dynamic programming over prefixes.

We also don't want to count each piece from scratch. Fix its start and let it grow by one value at a time. The new value changes `repeated` in one of three ways:

- Its first copy in the piece adds 0.
- Its second copy adds 2, because the first copy now counts too.
- Every later copy adds 1.

The picture below runs this on the same list. Each step adds one value to the piece, works out the total, and offers it to the box for that end. The box keeps the smaller amount.

<figure data-figure="grow"></figure>

### Why nothing is missed

The cheapest way to cut the list has some last piece. We try every start and every end, so we price that piece. We add it to the cheapest cost of the values before it.

That cost is final when we read it. A piece that ends just before `start` must begin earlier, and every earlier start is already done.

The usual slip is the step from one copy to two. Adding 2 there and nothing afterwards gives 12 on `nums = [1, 1, 1]` with `k = 10`. All three values repeat, so the answer is 13.

Cutting at every repeat fails too. On `nums = [2, 2, 2, 2]` with `k = 5` it pays for four pieces, 20 in total. One piece costs 5 + 4 = 9.

### Cost

There are about n²/2 pairs of start and end, and each takes constant work. That is O(n²) time, about half a million steps for 1000 values. The counts and `best` each hold about `n` numbers, so the space is O(n).
