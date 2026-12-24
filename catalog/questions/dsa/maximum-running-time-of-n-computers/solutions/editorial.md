## Try each minute in turn

A computer can switch batteries again and again, so there are far too many schedules to try. We need a way to test a length of run without building its schedule.

Sharing the charge evenly looks like a shortcut. In the second example, 21 minutes of charge for 3 computers is 7 minutes each. The picture below tries a run of 7 minutes.

<figure data-figure="even-share"></figure>

The even share fails because a battery runs one computer at a time. In a run of `T` minutes it can give at most `T`, however big it is. So count each battery as the smaller of its charge and `T`. Call the sum the usable minutes. The `n` computers need `n × T`.

If usable is less than needed, the run is impossible. If it is enough, a schedule always exists. The picture below builds one for 5 minutes. Watch battery 2, which is cut in two.

<figure data-figure="fill-lanes"></figure>

So the test is exact. Now try 1 minute, then 2, then 3, and stop at the first time that fails.

<figure data-figure="each-time"></figure>

This is correct, because a run that works also works when you stop it early. Once one time fails, every longer time fails too.

But the answer can be in the billions, and each test reads every battery. For `m` batteries that is O(m × answer) time and O(1) space.

## Search over the running time

We don't need to test every time on the way up. The picture below compares usable with needed for each one.

<figure data-figure="one-split"></figure>

The times split once, into those that work and those that are too long. We want the last one that works. A single test in the middle settles a whole side.

Keep two times, `low` and `high`, with the answer always between them. Start `low` at 0. Start `high` at the total charge divided by `n`, rounded down. No run can last longer than that, even with nothing wasted. Then test the middle time, `mid`.

- If `mid` works, every shorter time works too, so none of them is the longest. Move `low` onto `mid`, which may be the answer.
- If `mid` is too long, so is every longer time. Move `high` to `mid - 1`.

Stop when `low` and `high` meet. The picture below runs this on the same example.

<figure data-figure="halve-times"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A time is crossed out for one of two reasons. It is too long, or a longer time also works. The longest time that works is neither, so it is never crossed out.

### Traps

Round `mid` up. In `example-1`, rounding down leads to `low` at 3 and `high` at 4, where `mid` is 3 again. A run of 3 works, so `low` moves onto 3, where it already is, and the loop never ends.

Don't forget to cap each battery at `mid`. In `one-huge`, two computers share batteries of a billion, 1 and 1. Without the cap, every time up to the even share seems to work, so the result is 500,000,001. The answer is 2.

The total can reach 100 trillion minutes, so use 64-bit integers in C++ and Java.

### Cost

Each test reads all `m` batteries, and each test halves the range. That is O(m log(total / n)) time. The range is at most 100 trillion, so about 47 tests are enough. Only a few numbers are kept, so space is O(1).
