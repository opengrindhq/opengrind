## Follow every route back from the target

The token never aims at `n`. It may land there or fly over it, and many different routes lead there. For a target of 7 the routes are 2 + 2 + 3, 2 + 3 + 2 and 3 + 2 + 2. For a far target there are far too many to list by hand.

So look at the last jump only. It was a 2 from `n - 2`, or a 3 from `n - 3`. That gives the chance at `n`:

- the chance of ever landing on `n - 2`, times the chance of a 2, plus
- the chance of ever landing on `n - 3`, times the chance of a 3.

We add because the last jump was one or the other, never both. The same question now stands for the two earlier points, so a function can call itself until it reaches 0. The token starts there, so that chance is 1.

The picture below runs this with `n = 7`, `p = 75` and `x = 42`. Each line goes back one jump. Watch the points 2 and 1 near the end.

<figure data-figure="routes-back"></figure>

It is correct, because every route is followed. But each point asks about two earlier ones, and the same points come up in many branches. The time is about O(1.33^n), which never finishes for `n = 100000`. The space is O(n), for the calls that are open at once.

## Chance of landing at each point

A point's chance doesn't depend on which later point asks for it. So work it out once and write it down.

A point needs only the chances of the points 2 and 3 before it. Fill in the points in order, from 0 up, and both are ready when we read them. This is dynamic programming: each answer is built from smaller answers already stored.

The picture below runs the same example. Each row is one point, and each step fills one row. Watch the colours: blue goes with a jump of 2, orange with a jump of 3.

<figure data-figure="fill"></figure>

The last chance is 0.421875. That is just over 0.42, so the answer is 1.

### Why it is correct

The chance for 0 is right: the token starts there. Say every chance before `i` is right. The token gets to `i` only by a 2 from `i - 2` or by a 3 from `i - 3`. Those two never happen in the same walk, because no jump is short enough to go from `i - 3` to `i - 2`. So adding the two parts gives the exact chance for `i`.

The chances of all the points add up to more than 1, and that is fine. One walk lands on many points.

### Slips to avoid

- **Swapping the two chances.** The point 2 back goes with the chance of a 2. With `p = 50` both chances are equal and the slip stays hidden. With `n = 7`, `p = 75` and `x = 42` it gives 0.140625 and returns 0 instead of 1.
- **Using `>=` at the end.** The chance must be more than `x` percent. With `n = 2`, `p = 30` and `x = 30` they are equal, so the answer is 0.

Double-precision numbers are rounded, so an exact tie can come out a hair too high. With `n = 4`, `p = 10` and `x = 1`, the chance is exactly 1 percent, but `0.1 * 0.1` comes out slightly above `0.01`. The tests avoid such cases. If ties like this mattered, exact fractions would settle them for a small `n`.

### Cost

Each point takes two multiplications and one addition, so the time is O(n). The table takes O(n) space. Only the last three chances are ever read, so three variables would do.
