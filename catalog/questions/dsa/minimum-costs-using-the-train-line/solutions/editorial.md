## Track both routes at each stop

Express can be cheaper for a long stretch, but getting on it costs a fee. At the stop where you pay, you can't tell yet whether the fee will be worth it.

We could try every trip. Each stretch is ridden on regular or on express, so every extra stop doubles the number of trips. With 100,000 stops, that never finishes.

A tempting shortcut is to keep only the cheapest way to reach each stop, and ride on from there. The picture below tries it. Watch the total of 5 that is crossed out at stop 1.

<figure data-figure="one-arrival"></figure>

Arriving at stop 1 on express cost one more than arriving on regular. But the fee was already paid, so the next express stretch cost only its fare. The shortcut threw that away and had to pay the fee again.

So what must we remember about a trip? Take two trips that reach the same stop **on the same route**. From there on they have the same choices at the same prices. The cheaper one stays ahead, and the other can be dropped.

Two trips on different routes can't be compared like that. So we keep two totals for each stop: the least to be there on regular, and the least to be there on express.

Each new total has only two ways to come about:

- **On regular:** stay on regular, or come over from express for free. Take the smaller, then add the regular fare.
- **On express:** stay on express, or switch from regular and pay the fee. Take the smaller, then add the express fare.

At stop 0 the totals are 0 and `express_cost`, because you may switch before the first ride. The answer for each stop is the smaller of its two totals.

The picture below fills in both totals, one stop at a time. The small grid shows the two ways to be on each route. Watch stop 4, where paying the fee a second time is the better choice.

<figure data-figure="both-arrivals"></figure>

Tracking which situation you are in, and how you can move between them, is called a state machine. Here the situations are "on regular" and "on express". Building each stop's best totals from the stop before is dynamic programming.

### Why it is correct

Every trip reaches a stop on one of the two routes. It was on one of the two routes at the stop before, too. We weigh both, starting from totals that are already the least possible. So each new total is also the least possible.

The fee belongs to one move only, regular to express. Charge it for every express ride, and `regular = [9, 9, 9]`, `express = [1, 1, 1]` with a fee of 1 gives 13 for the last stop, not 4.

Both new totals must come from the old pair. In the code, `new_regular` and `new_express` are worked out first, and only then replace the old ones. Update regular too early, and the switch to express starts from the wrong stop. On the first example, that gives 6 for stop 2, not 5.

### Cost

Each stop takes the same few steps, so this is O(n) time. The totals themselves are two numbers, replaced at every stop. The returned array holds `n + 1` values, so the space is O(n).
