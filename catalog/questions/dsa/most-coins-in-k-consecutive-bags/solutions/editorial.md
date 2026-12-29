## Scan every candidate start

The line can be a billion bags long. We can't try a run at every bag, so we need to know which few runs could be the best.

Slide a run one bag to the right. One bag comes in, one goes out, and the rest stay. So the total changes by the coins that come in, minus the coins that go out.

The picture below slides a run of 4 bags along the last example. Watch the two rows where the sum peaks.

<figure data-figure="slide"></figure>

The first peak ends on the last bag of a stretch. The second starts on the first bag of one. That is no accident.

Take a run that does neither. As it slides right, the bag coming in never holds fewer coins than the one before it did. The bag going out never holds more. So if a slide right costs nothing, the next one costs nothing either, and we can go on until an edge lines up. If a slide right loses coins, then sliding left gains some, for the same reason. Either way we reach a run on an edge that holds at least as much.

So each stretch gives two runs to try: the one that starts on its first bag, and the one that ends on its last bag. If the second would begin before bag 1, we begin it at bag 1. We also try the run at bag 1.

To total a run, look at every stretch. Count the bags the two share, and multiply by the coins in each.

<figure data-figure="scan"></figure>

There are up to `2n + 1` runs, and each one checks all `n` stretches. That is O(n²) time. The list of runs to try, and the coins one run takes from each stretch, need O(n) space. With 100,000 stretches it is about 20 billion checks, which is too slow.

Trying only the runs that start on a stretch is a tempting shortcut. The test `ends-trap` breaks it. Bags 1 to 10 hold 1 coin each, bag 12 holds 5, and `k` is 3. The best run is bags 10 to 12, with 6 coins. Runs that start on a stretch reach only 5.

## Sort, keep running totals, test only the edges that matter

The scan adds up the same stretches again for every run. Instead, we can work out the coins from bag 1 up to any bag. A run holds the coins up to its last bag, minus the coins before its first bag.

First sort the stretches, so they go from left to right. Then walk them once, keeping the total so far. The same walk collects the runs to try.

<figure data-figure="totals"></figure>

These running totals are called prefix sums. They stop only at the ends of stretches, but a run can stop anywhere. To get the coins up to bag 10, find the last stretch that starts at or before bag 10. A binary search finds it: bags 9 to 12. The stretches before it hold 12 coins. Two of its own bags, 9 and 10, hold 2 each. That makes 12 + 4 = 16.

Two such lookups give any run's coins. The picture below tries the same five runs, and no step scans the stretches.

<figure data-figure="subtract"></figure>

The run from bag 7 wins with 10 coins: 16 up to bag 10, minus the 6 before bag 7.

### Where it goes wrong

A run often stops inside a stretch. Counting that whole stretch gives 14 on this example, not 10. A bag past the stretch's end adds nothing either, so take the smaller of the bag and the stretch's last bag.

The total can reach 1,000 × 1,000,000,000, which needs a 64-bit integer.

### Cost

Sorting takes O(n log n) time. Each of the `2n + 1` runs needs two binary searches, which is O(n log n) again. The sorted stretches, their totals and the list of runs take O(n) space.
