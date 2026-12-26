## Try every set of paid walls

The hard part is that a wall buys two things. Paying for it gets it painted, and also gives the free painter time for other walls. So the cheapest wall may be a poor buy, and so may the slowest one.

Work out what one paid wall is worth. It gets itself painted. While the paid painter spends `time[i]` units on it, the free painter can finish `time[i]` other walls. So it covers `1 + time[i]` walls.

A set of paid walls works when its counts add up to at least `n`, the number of walls. The simplest way is to try every set and keep the cheapest that works.

The picture below does this for `cost = [5, 3, 1]` and `time = [2, 1, 1]`. Each row is one set, and a crossed-out row covers too few walls.

<figure data-figure="sets"></figure>

Nothing is skipped, so the answer is right. But each new wall doubles the number of sets. That is O(2ⁿ · n) time and O(1) extra space. With 500 walls it would never finish.

## Cheapest cost for each number of walls covered

Look at the two crossed-out rows. Wall 1 alone covers 2 walls for 3. Wall 2 alone covers 2 walls for 1. Any set that uses wall 1 and leaves wall 2 unpaid gets cheaper if you swap them.

Two sets that cover the same number of walls need the same help from the walls still to come. So keep only the cheapest cost for each count. There are only `n + 1` counts, however many sets there are.

Take the walls one at a time. A wall is either not paid, and every cost stays, or it is paid. Then a set that covered `c` walls covers `c + 1 + time[i]`, and costs `cost[i]` more.

The picture below runs this on the second example, one wall a step. Each box is a count, and an arrow pays for the wall. Watch the third step, where an arrow would go past the last box. Covering more than `n` walls is as good as covering `n`, so those counts share that box.

<figure data-figure="counts"></figure>

This is dynamic programming, and this shape of it is the 0/1 knapsack. Each wall is taken once or not at all. The usual knapsack fills up to a limit, while this one must reach at least a target.

### One row is enough

The row after a wall reads only the row before it. So the code keeps one row, `best`, and changes it in place.

Now the order matters. The picture below goes back to the three walls and visits the counts from high to low.

<figure data-figure="down"></figure>

An arrow always points to a higher count. Going down, that count has already been read, so nothing reads a cost this wall has just changed. Going up would add the same wall again. On these three walls it pays for wall 2 twice and returns 2, but the answer is 4.

### Why it's correct

After each wall, `best[c]` is the cheapest set of the walls so far that covers `c`, or at least `n` for the last box. That set either leaves the new wall unpaid, so its cost was there already, or pays for it, so it came from a smaller count. Both are tried.

Three mistakes are common:

- **Forgetting the wall itself.** Counting only `time[i]` makes each paid wall look worse than it is. On the second example that returns 14, not 9.
- **Keeping only exact counts.** Walls that each take 1 unit always cover an even number of walls, never exactly 5. Without the shared last box there is no answer at all.
- **Buying the lowest cost per wall covered.** On `cost = [3, 6, 4, 100, 100]` and `time = [2, 4, 1, 1, 1]`, it buys wall 0 for 3. That leaves two walls, so it buys wall 1 too and pays 9. Wall 1 alone covers all five for 6.

### Cost

Each of the `n` walls visits `n + 1` counts, so the time is O(n²). For 500 walls that is about 250,000 steps. One row of `n + 1` costs is O(n) space.
