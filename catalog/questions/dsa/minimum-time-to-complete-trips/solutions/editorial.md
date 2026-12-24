## Check each minute in turn

The buses finish their trips at different moments, so no single division gives the answer. But suppose someone names a minute. Then counting is easy.

The picture below stops the clock at minute 5 of the first example. Watch the trips that are still under way there.

<figure data-figure="one-minute"></figure>

So divide the minute by each bus's trip time and round down. The sum is the number of trips finished by then.

Now try minute 1, then 2, then 3, and stop at the first one with enough trips. The picture below does this on the same example.

<figure data-figure="each-minute"></figure>

This is correct, because every earlier minute was tried first. But one bus that takes 10 million minutes, with 10 million trips to make, needs 10^14 minutes. Each minute tried reads all n buses. That is O(answer × n) time and O(1) space, which is far too slow.

## Binary search on the answer

More time never takes a finished trip away. So if one minute is enough, every later minute is enough too. If one minute is too early, every earlier minute is too early as well.

The picture below shows the count at every minute. Watch where the columns first reach the top of the orange band, the trips we need.

<figure data-figure="never-drops"></figure>

The minutes split once, into too early and enough, and we want the first one that is enough. We don't need to work out all those columns. One count in the middle settles a whole side.

Keep two minutes, `low` and `high`, with the answer always between them. Start `low` at 1. Start `high` at the time the fastest bus needs to make every trip alone. That is always enough, because the other buses can only add trips. Then count the trips at the middle minute, `mid`.

- If `mid` is enough, no later minute is the least. Move `high` onto `mid`, which may be the answer.
- If `mid` is too early, so is every earlier minute. Move `low` to `mid + 1`.

Stop when `low` and `high` meet. The picture below runs this. The crossed-out minutes never need another look.

<figure data-figure="halve-minutes"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A minute is crossed out for one of two reasons. It is too early, or a smaller minute is also enough. The least minute that is enough is neither, so it is never crossed out. `mid` is always below `high`, so each count shrinks the range, and one minute is left at the end.

### Traps

Reaching the target exactly is enough. In `strict-trap`, buses of 1 and 2 minutes must make 3 trips. By minute 2 they have made 2 + 1 = 3. A version that asks for more than 3 returns 3, but the answer is 2.

The time the fastest bus needs alone is only where `high` starts. In `fastest-alone-trap`, buses of 3 and 4 minutes must make 4 trips. The faster one alone takes 12 minutes, but together they need 8.

### Cost

Each count reads all n buses, and each count halves the range. The range starts at `min(time) × total_trips`, at most 10^14, so there are at most 47 counts. That is O(n log(min(time) × total_trips)) time. Only a few numbers are kept, so space is O(1).

Both the times and the trip counts can pass what 32 bits hold. Use 64-bit integers in C++ and Java.
