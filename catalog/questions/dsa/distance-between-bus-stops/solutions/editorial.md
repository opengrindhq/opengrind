## Sum one way round, take the rest from the total

A loop gives the bus two ways to reach any stop, and either one can be shorter. One of the two may also run past the last stop and back to stop 0.

The simple way is to drive both. Go forward from `start`, adding roads until you reach `destination`. Then do the same going backward, and keep the smaller sum. When the two stops differ, the two drives use each road once between them, so this takes O(n) time. It is already fast enough. But it needs two loops, and each must wrap round between the last stop and stop 0.

Look at which roads each drive used. No road is on both ways, and no road is left out. So **the two ways always add up to the whole loop**. Once we know one way and the total, a subtraction gives the other. We never have to drive it.

That lets us pick the easier way to add. Call the smaller stop number `low` and the larger one `high`. The way from `low` up to `high` uses roads `low` to `high - 1`. Those sit side by side in the list, so nothing wraps round. Swapping the two stops is safe, because a road is the same length in both directions.

One pass over the roads can build both sums. The picture below runs it on the first example. Watch each road turn blue or orange, and see what is left to work out at the end.

<figure data-figure="one-side"></figure>

### Why it is correct

Every road has a number. Either it is from `low` to `high - 1`, or it isn't. The first kind makes up one way, and all the others make up the other way. So the subtraction gives exactly the roads we did not add.

When both ways are equal, the smaller of the two is that same length. When `start` and `destination` are the same stop, no road is between them. One way is then 0, and so is the answer.

Road `high` must stay out of the sum. It leaves stop `high`, so it belongs to the other way. Adding it by mistake returns 5 on the first example, not 11.

### The traps

The first trap is to drive forward only. The picture below does this on roads `[2, 7, 1, 5]`, from stop 1 to stop 0. It drives 13, but going back one road is only 2.

<figure data-figure="forward-only"></figure>

The second trap is to add from `start` up to `destination` without putting them in order. The picture below tries it on roads `[3, 8, 2]`, from stop 2 to stop 1.

<figure data-figure="no-swap"></figure>

### Cost

Each road is read once, so the time is O(n). That is the same as driving both ways: the gain is simpler code, not speed. We keep a few numbers and no list, so the space is O(1).
