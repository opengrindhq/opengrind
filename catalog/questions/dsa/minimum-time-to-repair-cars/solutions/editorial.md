## Check every minute in turn

A low rank is fast, but every extra car costs a mechanic more than the one before. So the fast mechanics should get more cars, and it isn't clear how many more.

Turn the question round. Suppose someone names a minute. Then nothing has to be shared out: each mechanic just does as many cars as it can. The picture below stops the clock at minute 8 of the first example. Watch the bars that are still under way there.

<figure data-figure="one-minute"></figure>

A mechanic of rank `r` is done with `n` cars by minute `t` when `r × n × n` is at most `t`. So divide `t` by `r`, take the square root and round down. Add this up over the mechanics.

Now try minute 0, then 1, then 2, and stop at the first one with enough cars.

<figure data-figure="each-minute"></figure>

This is correct, because every earlier minute was tried first. But one mechanic of rank 100 with a million cars needs 10^14 minutes. Each minute tried reads all `n` mechanics. That is O(answer × n) time and O(1) space, which is far too slow.

## Hand out cars one at a time

We can also build the split. Each mechanic offers the minute it would be done if it took one more car. Give the next car to the smallest offer.

The picture below does this on the first example. Watch the blue cells: they are always the smallest ones in the grid.

<figure data-figure="next-car"></figure>

Each row only rises, so a mechanic's next offer is its smallest cell left. That makes the smallest offer the smallest cell left anywhere. Any split takes as many cells as there are cars, so its largest cell can't be below ours.

A heap, a structure that hands back its smallest item quickly, holds the offers. This takes O((n + cars) × log n) time and O(n) space. It passes, but a million cars means a million turns of the heap.

## Binary search on the answer

Go back to naming a minute. More time never takes a finished car away. So if one minute is enough, every later minute is enough too. If one is too early, every earlier one is as well.

The picture below shows the count at every minute. Watch where the columns first reach the top of the orange band, the cars we need.

<figure data-figure="never-drops"></figure>

We want the first minute that is enough, and one count in the middle settles a whole side.

Keep two minutes, `low` and `high`, with the answer always between them. Start `low` at 0. Start `high` at the time the fastest mechanic needs to repair every car alone, which is always enough. Then count the cars at the middle minute, `mid`.

- If `mid` is enough, no later minute is the least. Move `high` onto `mid`, which may be the answer.
- If `mid` is too early, so is every earlier minute. Move `low` to `mid + 1`.

Stop when `low` and `high` meet. The crossed-out minutes never need another look.

<figure data-figure="halve-minutes"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A minute is crossed out for one of two reasons. It is too early, or a smaller minute is also enough. The least minute that is enough is neither, so it is never crossed out.

### Traps

Splitting the cars evenly ignores the ranks. In `split-with-slow-mechanic`, ranks 1 and 100 share 10 cars. Five cars keep the rank 100 mechanic busy for 100 × 5 × 5 = 2,500 minutes. The answer is 100: nine cars for one and one for the other.

Reaching the number of cars exactly is enough. In `tie-pair`, two mechanics of rank 3 finish 2 cars by minute 3. A version that asks for more than 2 returns 12.

### Cost

Mechanics of the same rank always finish the same number of cars. So count how many mechanics hold each rank, once, in O(n). There are only 100 ranks, so each check then takes at most 100 steps.

The range is at most 10^14 minutes, and each check halves it, so there are at most 47 checks. That is O(n + log(min rank × cars²)) time. The 100 rank counts never grow, so space is O(1).

The answer can pass what 32 bits hold. Use 64-bit integers in C++ and Java.
