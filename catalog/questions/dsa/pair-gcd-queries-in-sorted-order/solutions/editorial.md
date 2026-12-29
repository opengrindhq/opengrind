## Work out every pair

The sorted list is easy to describe and too big to build. Still, building it is the place to start, because it shows what a query really asks.

Take every pair of positions, work out its gcd, and sort the results. A query is then a single lookup.

The picture below does this for `[6, 4, 6, 3]`. Each cell of the triangle is one pair of positions. Notice that the two 6s make a pair of their own.

<figure data-figure="every-pair"></figure>

No pair is skipped, so the list is right. But 100,000 numbers make about 5 billion pairs. The list takes O(n²) space. Working out the gcds and sorting them takes O(n² log(nV)) time, where V is the largest number. Both are far too much.

## Count pairs by gcd, then search

Look at the sorted list again: 1, 2, 2, 3, 3, 6. Equal values sit together, and there are at most 50,000 different ones. So we don't need the list. We only need to know how many pairs have each gcd.

### Count without looking at pairs

If two numbers are both multiples of `g`, then `g` divides both. So their gcd is `g` or a larger multiple of `g`. No other pair can have gcd `g`.

That gives the count. If `t` numbers are multiples of `g`, they make `t × (t - 1) / 2` pairs. **Take away the pairs already counted under `2g`, `3g` and so on, and what is left has gcd exactly `g`.** This is inclusion-exclusion over multiples: count too many, then remove the extra.

Those larger counts must be ready first, so work from the largest value down.

The picture below runs this on the same four numbers. Watch the orange counts. They are the pairs each step takes away.

<figure data-figure="exact-counts"></figure>

### Turn counts into positions

Now add the counts up from the smallest value. The running total at `v` says how many pairs have a gcd of `v` or less. Those pairs fill the front of the sorted list. Positions start at 0, so they are exactly the positions below the total.

<figure data-figure="running-totals"></figure>

So the answer to query `q` is the first value whose running total is above `q`. The totals never go down, so a binary search finds it.

<figure data-figure="find-position"></figure>

### Why it's correct

Every pair has one gcd. When the walk down reaches that value, the pair is among the multiples and hasn't been counted yet. At every smaller value that divides it, the pair is taken away again. So each pair is counted once, in the right place.

### Where it goes wrong

- **Stopping at a total equal to `q`.** A total of 3 covers positions 0, 1 and 2, not 3. On `[4, 6, 9, 10]` with queries 0, 2 and 5, that mistake answers 0, 1 and 2. The right answers are 1, 2 and 3.
- **Dropping repeated numbers.** Four 9s make six pairs. With one 9 left, there are none.
- **Taking away the pairs of multiples, not the exact counts.** In `[2, 4, 6, 8]`, the 4 and 8 share the gcd 4. At 1, that pair would come off twice, once for 2 and once for 4.
- **Counting in 32 bits.** Five billion pairs don't fit. Use 64-bit counts in C++ and Java.

### Cost

Counting the numbers takes one pass. Value `g` then visits at most `V / g` multiples. Added up over every `g`, `V + V/2 + V/3 + …` is about V log V, roughly 600,000 visits for V = 50,000. Each query is one binary search over V totals.

With `m` queries, that is O(n + V log V + m log V) time. The three lists of counts take O(V) space, however many pairs there are.
