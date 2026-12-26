## Try every pair of lists

The lowest and highest values of all could be far apart and still not count. They may sit in the same list. So the distance has to be measured between two different lists.

Start with just two lists. Take any value in one of them. Every value in the other list lies between that list's two ends, so one of the ends is the farthest from it. The same holds the other way round. So the farthest pair is always one list's largest value and the other's smallest.

Which list gives the largest? Either could, so try both ways. That is two sums for each pair of lists. The lists are sorted, so the ends are simply the first and last values.

The picture below runs this on the fourth example. Each bar is a list, and the grid has a white cell for every pair of lists. Each step fills one row.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. But 100,000 lists make about 5 billion pairs. With `m` lists that is O(m²) time and O(1) space, which is too slow.

## Keep the lowest and highest values seen so far

Read the lists in order, and look at one new list. Brute force measures it with every list before it. Does it have to?

Its largest value goes farthest against the lowest value before it. Its smallest value goes farthest against the highest value before it. The picture below draws both gaps, for a new list with four lists before it.

<figure data-figure="two-numbers"></figure>

So two numbers stand in for all the earlier lists: `low`, the smallest value seen so far, and `high`, the largest. Each new list needs two sums, however many lists came before:

- `up` is its largest value minus `low`.
- `down` is `high` minus its smallest value.

Keep the best distance, then let the new list move `low` and `high`. This is a single pass that keeps a running minimum and maximum.

The picture below runs it on the fourth example. Watch the grid: two sums now cover a whole column, one new list with every list before it.

<figure data-figure="walk"></figure>

### Why nothing is missed

Take any two lists. One of them arrives later. At that moment `low` and `high` already include the earlier one, so its values can't beat `up` and `down`. And neither sum is ever a distance that doesn't count, because `low` and `high` come only from earlier lists.

That last part depends on the order. Measure first, then update. On `[[3, 4], [0, 10]]`, updating first sets `low` to 0 from the second list. Then its own 10 is measured against its own 0, and the code returns 10. The answer is 7.

Both sums matter too. On `[[1, 10], [0, 2]]`, the farthest pair is 10 and 0, which is `down`. Code that only works out `up` returns 1.

### Cost

There are `m` lists. Each takes two reads, two sums and a few comparisons, whatever its length. That is O(m) time. Only `low`, `high` and the best distance are kept, so it is O(1) space.
