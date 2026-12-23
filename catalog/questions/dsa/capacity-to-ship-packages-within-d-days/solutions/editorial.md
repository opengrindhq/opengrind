## Try each capacity from the heaviest package up

A small ship needs too many days, and a big one wastes space. The best capacity isn't written anywhere in the weights.

But checking one capacity is easy: load the ship and count the days. Put each package in the open day if it fits. If it would push the day over the capacity, start a new day with it.

Every package ships whole, so no capacity below the heaviest package can work. Start there. The picture below loads the first example at capacity 5, then at 6. Watch for the third day, which is one too many.

<figure data-figure="load-days"></figure>

Taking as much as fits each day is safe. Leaving a package behind only gives later days more to carry. So no other loading uses fewer days. Taking the most you can at each step like this is called greedy.

If a capacity needs too many days, raise it by one and load again. The picture below does this for the packages 2, 3, 5 and 4, with 2 days.

<figure data-figure="each-capacity"></figure>

The first capacity that fits is the answer, because every smaller one failed. But the total weight can reach 25 million. With one day allowed, that total is the answer, and every capacity on the way costs a walk over the whole line. That is O(n × S) time, where S is the total weight. Keeping the loads takes O(n) space.

## Binary search over the capacity

Look at the days needed in the last picture. Capacities 5 to 8 all took 3 days, and we checked each one.

If a capacity works, every bigger one works too, because the same loads still fit. So the capacities split once: too small on the left, big enough on the right. One check in the middle settles a whole side.

Keep two capacities, `lo` and `hi`, with the answer always between them. `lo` starts at the heaviest package. `hi` starts at the total weight, which one day can take. Then check the middle capacity, `mid`.

- If `mid` fits, drop every bigger capacity. Move `hi` onto `mid`, which may be the answer.
- If `mid` needs too many days, drop it and every smaller one. Move `lo` to `mid + 1`.

The picture below runs this on the same packages. A crossed-out capacity never needs a check.

<figure data-figure="halve-capacities"></figure>

Three checks find 9, where going one by one took five. Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A capacity is dropped for one of two reasons: it is too small, or a smaller one also works. The answer is neither, so it is never dropped. `mid` is always below `hi`, so each check shrinks the range until one capacity is left.

### Two traps

A capacity that needs exactly `days` days still works. In the picture, 9 takes exactly 2 days. A check for fewer than 2 days rejects it and ends on 14. That is `two-day-exact-fit`.

It is also tempting to start `lo` at the average load, the total divided by `days`. In `heavy-package-in-middle`, the weights are 1, 1, 100, 1, 1 with 3 days, so the average is 34. At 34, the count gives the 100 a day of its own and never notices that it is too heavy. It returns 34, but the answer is 100. Starting `lo` at the heaviest package rules this out.

### Cost

Each check is one walk over `n` packages. The range holds at most 25 million capacities, so about 25 checks are enough. That is O(n log S) time. The check only counts days and keeps the open day's load, so space is O(1).
