## Walk both ways at every position

Changing one letter never affects another, so each position can be priced alone. The hard part is the price. From `z` you can reach `f` in 6 shifts forward or 20 shifts backward, and the longer way may be the cheaper one.

No other route can win. Costs are never negative, so turning back or going round again only adds to the bill.

So walk both ways. A shift pays the cost of the letter it leaves, so a walk pays for its starting letter and never for its target. Keep the cheaper total and add it to the answer.

The picture below does this for the first example. Look at position 1: fewer shifts, higher cost.

<figure data-figure="both-walks"></figure>

Going from `z` to `b` takes 2 shifts one way and 24 the other. Any two different letters are 26 shifts apart in total, so every position costs about 26 additions. That is O(26 × n) time and O(1) space. For 100,000 letters it makes 2.6 million additions, and most of them repeat earlier ones.

## Price every pair of letters once

Where is the repeated work? The picture below takes only the forward walks, one shift at a time. Compare the two lines of totals.

<figure data-figure="one-walk"></figure>

The walk to `f` passes `a`, `b`, `c`, `d` and `e`. Its running total at `b` is exactly the forward price from `z` to `b`. So the second walk found nothing new.

Let the walk go on through 25 shifts, and it has the forward price from `z` to every letter. A second walk does the same backward. The smaller of the two totals at each letter is the final price.

Do this from each of the 26 letters and keep the results in a table. `best[a][b]` is the cheapest way to turn letter `a` into letter `b`. A running total like this is called a prefix sum.

Now read the strings. Each position is one lookup, as the picture below shows with the table's line for `z`.

<figure data-figure="row-of-z"></figure>

The prices read are 0, 23 and 5, which add up to 28. The 23 comes from the backward walk, and nobody had to compare again to know it.

### Why it's correct

For each pair of letters there are only two routes worth taking, and the table holds the cheaper one. Positions don't affect each other, so the cheapest total is the sum of the cheapest prices.

Two slips give wrong answers on small inputs. One is choosing the way with fewer shifts. When a single forward shift costs 100 and the 25 backward shifts are free, the answer is 0, not 100. The other is paying for the letter a shift lands on. On the first example that gives 23 instead of 28.

Use 64-bit integers for the totals. A position can cost up to 13 billion, which already passes 32 bits, and there can be 100,000 positions.

### Cost

Filling the table takes 26 starting letters times 25 shifts, each way. That is the same small amount of work however long the strings are. Each position then takes one lookup, so the time is O(n + 26²). The table takes O(26²) space.
