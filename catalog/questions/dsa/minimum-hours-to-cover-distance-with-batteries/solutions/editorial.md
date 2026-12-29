## Try every plan

A charge costs an hour, but it does two jobs. It adds a unit, and it makes the next walk cheap again. The hard part is choosing when to stop and charge.

One thing is fixed. Every plan walks `distance` hours. So the fewest hours means the **fewest charges**.

The simplest way is to try both choices from every point: walk if the battery can pay, or charge. We can also limit the charges. With one charge between every two walks, no walk ever drops the battery. So no plan needs more than `distance - 1` of them.

The picture below tries every plan of the first example. Each line down is one hour.

<figure data-figure="plans"></figure>

This is correct, because no plan is skipped. But each hour can double the number of plans, and a plan can last almost `2 × distance` hours. That is O(4^distance) time. The space is O(distance), for the plan being tried.

## Track run length and charges mile by mile

Trying everything is slow, so a simple rule is tempting: walk while the battery can pay, and charge only when it can't. The next picture runs that rule on 8 miles and 11 units.

<figure data-figure="too-greedy"></figure>

The rule takes 10 hours, but 9 are enough. Drops grow along a run, so a long run pays its most at the end. Charging a little early can save more than it costs. We can't tell when from the battery alone, so we have to compare plans.

We don't need to compare all of them. Stop two plans after the same mile. Suppose they have made the same number of charges, and their current runs are equally long. From here, the same hours cost both of them the same. So the plan that has **dropped less so far** can do anything the other can. Forget the other one.

That leaves one number for each pair of run length and charges: the least total drop. We keep them in a grid, and update it mile by mile:

- **Charge.** The run goes back to 0. So each column passes only its least number to the top row of the next column.
- **Walk.** A run of `r` drops the battery by `r` and becomes a run of `r + 1`. The number moves down one row and grows by `r`.

With `c` charges there are `battery + c` units to spend. If a total goes over that, the battery would be below 0, so the plan is dropped.

The picture below fills the grid for the second example. Watch the column with no charges: it empties at mile 3.

<figure data-figure="miles"></figure>

After the last mile, the leftmost column that still holds a number gives the fewest charges. Add `distance` to get the hours. Working through a problem one stage at a time, and keeping the best result for each situation, is called dynamic programming.

### Why nothing is missed

Every hour is a charge or a walk, and the grid tries both for every situation it holds. A plan leaves the grid for one of two reasons. Its battery couldn't pay, or a plan in the same situation had dropped no more. Neither can lose the best answer.

### The trap

Both numbers are needed. Suppose we keep only the least drop for each number of charges, and forget how long the run is. A plan that dropped less may be deep in a long run, with a dear walk next. On 10 miles with an empty battery, that version returns 16 hours, but the answer is 15.

### Cost

There are `distance` miles. For each one we visit a grid of about `distance × distance` cells, twice. That is O(distance³) time, about 450,000 cell visits for 60 miles. Only the current grid and the next one are kept, so the space is O(distance²).
