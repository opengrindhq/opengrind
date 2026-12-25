## Try each speed from the bottom

It looks like one division. In the first example the rides add up to 9 km, and 3.5 hours are allowed. Speed 3 covers 9 km in 3 hours.

But trains leave only at whole hours, and the waits add up. The picture below puts that trip on a clock, then tries one speed more.

<figure data-figure="one-trip"></figure>

So take the rides one at a time. Every ride but the last takes `dist[i] / speed` hours, rounded up, because the next train leaves on the hour. The last ride takes its exact time.

Now try speed 1, then 2, then 3, and stop at the first one on time.

<figure data-figure="try-each"></figure>

This is correct, because every smaller speed was tried first. But the answer can be as large as 10^7, and each try reads every ride. That is O(n × answer) time and O(1) space. With 100,000 rides and an answer of 100,000, it is 10 billion steps.

## Binary search on the speed

Go faster, and no ride takes longer. So you never miss a train you caught before, and you never arrive later. If one speed is on time, every faster speed is too.

The picture below shows the arrival at each speed in the fourth example. Watch where the columns first fit inside the orange band, the hours allowed.

<figure data-figure="one-split"></figure>

The speeds split once, into late and on time, and we want the first one on time. Keep two speeds, `low` and `high`, with the answer always between them. They start at 1 and 10^7. If 10^7 itself is late, return -1.

Then try the middle speed, `mid`.

- If `mid` is on time, no faster speed is the smallest. Move `high` onto `mid`, which may be the answer.
- If `mid` is late, so is every slower speed. Move `low` to `mid + 1`.

Stop when `low` and `high` meet. Halving a range of possible answers like this is called binary search on the answer.

### Compare without decimals

The arrival is `whole_hours + last / speed`, where `last` is the last ride. That division can round, and a trip that is exactly on time could look late. So multiply both sides by `100 * speed`. The hour has at most two decimals, so every number is then whole.

### Cost

Each try reads all n rides. A range of 10^7 speeds needs about 24 tries. That is O(n log M) time, with M = 10^7, and O(1) space.

## Start high at a speed known to be on time

We can say more about `high`. From the longest ride up, every ride before the last takes exactly one hour. So the last train can leave at hour `n - 1`, and never earlier.

If no time is left after that, no speed works: return -1. Otherwise the last ride needs a speed of at least `last / left`, where `left` is the time left. Start `high` at that speed, rounded up, or at the longest ride, whichever is larger. That speed is surely on time.

The picture below runs the search from there on the fourth example. The crossed-out speeds never need another look.

<figure data-figure="halve-speeds"></figure>

### Why nothing is missed

A speed is crossed out for one of two reasons. It is late, or a smaller speed is also on time. The smallest speed on time is neither, so it stays. `mid` is always below `high`, so each try shrinks the range until one speed is left.

### A trap

The longest ride alone can be too low for `high`. In `waits-after-last-trap`, the rides are 1 and 2 km with 1.5 hours. Half an hour is left for the last 2 km, so the answer is 4.

### Cost

The time left is at least 0.01 hours and a ride is at most 10^5 km, so `high` is never above 10^7. The time is O(n log H), where H is that first `high`. Space is O(1).
