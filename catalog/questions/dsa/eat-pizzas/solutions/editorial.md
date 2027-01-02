## Try every order of the days

An even day gains only the second-heaviest of its four. So it eats one pizza above its gain and gets nothing for it. We'll call that pizza spent. The hard part is choosing which pizzas to spend.

Rank the pizzas from heaviest to lightest. An odd day uses one heavy pizza and gains it. An even day uses two: it spends one and gains the next. Light pizzas fill up each four, since they never count.

The day numbers don't limit which pizzas a day may eat. So we can plan the days in any order, each one using the heaviest pizzas left. Which order is best?

We can try them all with a grid of best totals. A box holds the best total for some number of odd and even days. Those counts fix how many heavy pizzas are gone. The last day planned gains the last of them, whichever kind of day it was. So each box is that gain plus the better of two earlier boxes.

The picture below fills the grid for the fourth example. Blue means the last day was even, and orange means it was odd. Watch which colour wins.

<figure data-figure="every-order"></figure>

This is dynamic programming: each box is built from smaller ones already worked out. But 200,000 pizzas make 50,000 days, and a grid of about 625 million boxes. That is O(n²) time and O(n²) space, which is too much.

## Plan every odd day before any even day

Blue won every time there was a choice. Ending on an even day was always at least as good, and there is a reason.

Take three pizzas in a row, `a ≥ b ≥ c`, used by one even day and one odd day. If the even day is planned first, it spends `a` and gains `b`. The odd day gains `c`. Now swap the two days. The odd day gains `a`, and the even day spends `b` and gains `c`. The total changes from `b + c` to `a + c`, which is never less.

Keep swapping, and every odd day moves ahead of every even day. So one order is enough, and the grid isn't needed. Choosing the best-looking step each time, and proving it with a swap, is a greedy algorithm with an exchange argument.

Sort the pizzas from heaviest to lightest. Give each odd day the next pizza. Then give each even day the next two, and add only the second. The picture below does this on the same sixteen pizzas.

<figure data-figure="odd-days-up-front"></figure>

### Why calendar order fails

It is tempting to plan day 1, then day 2, then day 3. The picture below shows what that costs.

<figure data-figure="in-calendar-order"></figure>

Day 2 spends the 11, which day 3 could have gained. The total is 34 instead of 36. With only one or two days the two plans agree, so a small test won't show the mistake.

### Cost

Sorting takes O(n log n) time, and the walk over the days is O(n). The sorted copy takes O(n) space. The total can reach 5 billion, so it needs a 64-bit integer in C++ and Java.
