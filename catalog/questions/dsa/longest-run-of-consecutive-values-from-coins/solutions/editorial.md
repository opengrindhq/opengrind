## Mark every sum

It is easy to check that one amount can be made, once you see the coins. It is hard to be sure that an amount can't. There are far too many choices of coins to list them all.

So go the other way. Put the coins in one at a time, and mark every amount they make. A new coin `c` keeps every amount made before. It also adds `c` to each of them. When all the coins are in, count the marks up from 0. The first amount without a mark is `m`.

The picture below does this for `coins = [5, 1, 3]`, one row for each coin. Watch every amount in one row move right by the new coin in the next.

<figure data-figure="mark"></figure>

The code keeps one row and fills it from high amounts down to low. Going up would meet marks this coin has just made, and use the coin again.

This is always correct, but it has a mark for every amount up to the total. With `n` coins and a total of `S`, it takes O(n · S) time and O(S) space. The total can reach 1.6 billion, so this is far too slow.

## Sort, then extend the run

We only need the first amount that can't be made. Everything below it can be, so one number describes it all. Call it `reach`: every amount from 0 to `reach - 1` can be made. With no coins, only 0 can be made, so `reach` starts at 1.

What does one more coin do to that? The picture below starts with the coins 1 and 2, so `reach` is 4. Then it tries a 2, a 4 and a 5 as the next coin. Watch where the blue amounts start.

<figure data-figure="one-more"></figure>

So one comparison is enough. A coin of at most `reach` leaves no amount out, and `reach` grows by that coin. A bigger coin can't help make `reach`.

A coin that is too big now may still fit later, once smaller coins have moved `reach`. So sort the coins and take the smallest first. Then, when a coin is too big, every coin after it is too big as well, and we can stop.

The picture below runs this on `coins = [20, 6, 1, 2, 6, 1]`. Before each step, check whether `c` is past the lower arrow.

<figure data-figure="walk"></figure>

If no coin is too big, all of them are taken, and `reach` ends at the total plus one. If no coin is worth 1, the first coin is already too big, and the answer is 1. A scan like this, which decides each coin once and never goes back, is called a greedy method.

### Why nothing is missed

Adding `c` to each amount from 0 to `reach - 1` makes every amount from `c` to `reach + c - 1`. When `c` is at most `reach`, this stretch meets the old one, so there is no gap.

When `c` is bigger than `reach`, any choice that uses `c` or a later coin adds up to more than `reach`. The earlier coins add up to `reach - 1` in all. So nothing makes `reach`.

### Traps

**Walking the coins in the order given.** For `[4, 1, 1, 1, 1]` this stops at the 4 and returns 1. But the four 1s come first in order, and then the 4 fits. The answer is 9.

**Total plus one.** For `[20, 6, 1, 2, 6, 1]` this gives 37, but 5 can't be made. It is right only when no coin is too big.

**Refusing a coin equal to `reach`.** For `[1]` this returns 1. But the 1 makes an amount of 1, so the answer is 2.

### Cost

Sorting takes O(n log n) time, and the walk after it looks at each coin at most once. So the whole method takes O(n log n) time. The sorted copy of the coins takes O(n) space.
