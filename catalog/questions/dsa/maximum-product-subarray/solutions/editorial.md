## Multiply out every subarray

A long run isn't always a bad one when its product turns negative. One more negative value makes it positive again, and large.

So the simplest plan is to try them all. A subarray is a run of neighbours. Pick a start, stretch the run one value at a time, and multiply as you go. Keep the best product seen.

The picture below does this on the first example. The grid has a cell for every run: row is where it starts, column where it ends. Each step fills one cell, and the best so far is green.

<figure data-figure="every-run"></figure>

It is correct, because every run gets its cell. But 20,000 values make about 200 million runs. That is O(n²) time and O(1) space, which is too slow.

Now read the finished grid by columns. The last column holds every run that ends at the 3. Each is a product from the column before, times 3, or the 3 alone. So a column can be worked out from the one before it. The question is how much of that column we need.

## Keep the largest and smallest running product

Multiplying by a positive value keeps products in order. Multiplying by a negative value turns the order round. Either way, the two ends of the order stay the ends.

The picture below shows both cases. Three runs end at one value, and the next value is -1, or else 3. Watch where the smallest product goes, and where the middle one lands.

<figure data-figure="flip"></figure>

So each place needs only two numbers: the largest and the smallest product of a run ending there. For the next value `x`, there are three products to compare:

- `x` alone, a new run
- the largest so far, times `x`
- the smallest so far, times `x`

The biggest of the three is the new largest, and the least is the new smallest. The answer is the best `largest` seen at any place.

The picture below walks `[-2, 3, 2, -1, 0, 5]`. The boxes on top are the three products, and the table keeps the results. Green is the largest and blue is the smallest. Watch the -1: the green box is the one made from the old smallest.

<figure data-figure="walk"></figure>

### Why nothing is missed

Every run ends somewhere, and at each place we know the largest product of the runs ending there. Any product between the two kept ones stays between them after the next multiplication. So dropping it can't change a later answer.

Keeping only the largest is the common mistake. On `[-2, 3, -4]` it returns 3. It threw away the -6, and -6 × -4 = 24 is the answer.

There are two smaller traps. Start `best` at the first value, not at 0: on `[-9]` the answer is -9. And work out both products before you change `largest`. The new `smallest` needs the old one.

### Cost

Each value takes two multiplications and a few comparisons, so the time is O(n). Only three numbers are kept, so the space is O(1). Walking once and keeping the best result ending at each place is Kadane's algorithm, here with two numbers in place of one.
