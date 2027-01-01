## Try every split

We know two totals, but neither one tells us a count on its own. Many splits give 7 vehicles. Only one of them has 20 wheels.

Once we pick the number of four-wheelers, the rest must be two-wheelers. So there is only one number to find.

The simplest way is to try. Start with no four-wheelers, then one, then two. Count the wheels for each split, and stop when the count matches.

The picture below does this for 7 vehicles and 20 wheels. Watch the count in the lower grid: it goes up by the same amount every time.

<figure data-figure="every-split"></figure>

Nothing is missed, because every possible number of four-wheelers gets its turn. The loop must include the last one, where all the vehicles are four-wheelers.

With `v` vehicles there are up to `v + 1` splits, so this takes O(v) time and O(1) space. That is fast enough here, but it can be 100,001 tries for one answer.

## Solve the two totals directly

The count started at 14 and rose by 2 with each four-wheeler. So we don't need to try. We can work out how many steps of 2 it takes to reach 20.

**A four-wheeler is a two-wheeler with 2 more wheels.** Give every vehicle 2 wheels first. Each wheel left over must be on a four-wheeler, and each four-wheeler takes exactly two of them.

The picture below hands out the same 20 wheels this way. Watch the orange wheels go on in pairs.

<figure data-figure="hand-out"></figure>

In code, that is three lines: `extra = wheels - 2 * vehicles`, then `four = extra / 2`, then `two = vehicles - four`.

Algebra gives the same result. The vehicles say `two + four = vehicles`, and the wheels say `2 * two + 4 * four = wheels`. Take the first away from the second twice, and `2 * four = wheels - 2 * vehicles` is left. This is called solving a system of two linear equations.

### Why it's correct

Every step was forced. Both kinds have at least 2 wheels, and the extra wheels can only be on four-wheelers. So no other split fits both totals.

The limits keep the counts sensible. `wheels` is even, so the extra wheels always divide by 2. It is at least `2 * vehicles`, so `four` is never below 0. It is at most `4 * vehicles`, so `two` is never below 0 either.

### The trap

It is easy to forget the halving and take the extra wheels as the number of four-wheelers. The picture below does that with 10 vehicles and 30 wheels.

<figure data-figure="one-each"></figure>

That mistake returns `[0, 10]`, but the answer is `[5, 5]`. A quick check finds it: multiply your counts back and see if they give the wheels you started with.

### Cost

There are a few sums, whatever the size of the input. That is O(1) time and O(1) space.
