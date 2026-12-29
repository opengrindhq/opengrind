## Cheapest choice among the last three positions

One raise can fix up to three runs at once. The hard part is choosing which numbers to raise.

Raising a number past `k` gains nothing, and stopping short of `k` helps no run. So a number is either left alone or raised to exactly `k`. That costs `k - nums[i]`, or 0 if the number is there already.

The simplest way is to try every set of numbers to raise. With `n` numbers there are 2ⁿ sets, which is hopeless beyond a few dozen.

### Why fixing runs in order fails

A quicker idea is to walk left to right and fix each run as we meet it, by raising its tallest number. The picture below does that on five zeros with `k = 1`.

<figure data-figure="raise-as-you-go"></figure>

The rule looks at one run at a time. It can't see that a raise further right would also cover the runs that follow.

### How far apart the picks can be

Call the numbers we count on to reach `k` our picks. Some picks are free, because they are tall enough already. Every run of three must contain a pick. The picture below shows what that means for two picks in a row.

<figure data-figure="widest-gap"></figure>

So the pick before place `i` is at `i - 1`, `i - 2` or `i - 3`. Any further back leaves a run with no pick.

That is the insight: to know the cheapest way to pick place `i`, we need only the totals of the three places before it.

### Fill in one total per place

Let `best[i]` be the least total when place `i` is picked and every run before it has a pick. Take the cheapest of the three totals before it and add the cost of place `i`. The first three places need no earlier pick, so their total is their own cost.

The picture below fills these totals on the first example. Watch the blue and orange cells: they are the only earlier totals each place looks at.

<figure data-figure="three-back"></figure>

The free 6 at place 1 serves the first two runs. Raising the 3 at place 4 costs 2 and serves the other two. Building each total from a few earlier ones, kept in a list, is called dynamic programming.

### Why it's correct

Any good list has picks at most three places apart. So the pick before `i` is always one of the three we compare, and its cheapest total is already worked out. The last run needs a pick too, which puts the last pick in one of the last three places. The answer is the smallest of those three totals.

Both limits matter. The test `falling` shows it: its numbers fall from 9 to 0, and `k = 6`. If a place may build on any earlier total, the code returns 4 instead of 5. It raises only the 2, and leaves 5, 4 and 3 as a run with no pick. If the answer is the smallest of all the totals, the code returns 0, and the last run has no pick.

### Cost

Each place compares three totals, so the time is O(n). The list `best` takes O(n) space. Only its last three values are ever read, so three variables would bring that down to O(1).

The answer can pass 33 trillion, when 100,000 zeros must reach a billion. In Java and C++ the totals need a 64-bit type.
