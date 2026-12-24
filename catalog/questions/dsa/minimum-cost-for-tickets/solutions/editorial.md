## Best cost for each day, looking back 1, 7 and 30 days

A long pass is a bargain only if you travel enough while it lasts. So the right pass for one day depends on the days around it.

Simple rules fail. One rule is to buy the pass with the lowest price per travel day. Take `days = [1, 15, 17, 18, 19]` with costs 5, 8 and 14. On day 1 the thirty-day pass covers all five days for 14, which looks best. But a one-day pass on day 1 and a seven-day pass on day 15 cost only 13.

We could try everything. At each uncovered travel day, buy each of the three passes in turn, then carry on after it ends. That finds the best answer, but `n` travel days can make 3ⁿ paths. Most of them ask the same thing again: what is the cheapest way to cover the days from here on?

So answer each day once. Work forward, and write down the cheapest cost of covering every travel day up to each day.

Some pass must cover today. We can always time it to end today. If it ran on past today, buying it earlier would still cover today, and just as many of the days before. Now the pass splits the calendar cleanly. The days it covers are paid for, and the days before it have a cost we already wrote down.

That leaves three sums on a travel day:

- the cost up to 1 day back, plus a one-day pass;
- the cost up to 7 days back, plus a seven-day pass;
- the cost up to 30 days back, plus a thirty-day pass.

Keep the smallest. A day with no travel needs no pass, so it repeats the cost before it.

The picture below runs this on the fourth example. Each step works out one travel day, in purple. The tinted stretches are the days each pass would cover, with the cheapest pass in green. Watch day 9. The seven-day pass wins for the first time, because it reaches back over day 4 and day 8.

<figure data-figure="day-by-day"></figure>

Working out the best answer for each smaller stretch, then building on it, is called dynamic programming.

### Why nothing is missed

The best cover ends with one of three passes, and we try all three. The days before that pass must also be covered as cheaply as possible, or the whole cover could be made cheaper. That cheapest cost is the one we wrote down.

The passes chosen can change along the way. Up to day 8, three one-day passes are best. Up to day 9, a seven-day pass replaces two of them. We never commit to a pass, only to a cost.

### The traps

A look back can land before day 1. There is nothing to pay for there, so use the cost of day 0, which is 0. Don't drop the pass. With `days = [1]` and costs 9, 2 and 50, a seven-day pass for 2 is the answer, even with one day to cover. Skipping it gives 9.

Count the days a pass lasts with care. A seven-day pass ending on day 10 covers days 4 to 10, so look back to day 3. Looking back 6 days instead gives 14 on the second example, where the answer is 11.

### Cost

Let `D` be the last travel day, at most 365. Each day takes at most three sums, and marking the `n` travel days takes one pass over the list. That is O(n + D) time. There is one cost for each day, so O(D) space.
