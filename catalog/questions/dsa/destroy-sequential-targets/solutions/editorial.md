## Count the targets from every seed

The best seed has to be one of the targets, but nothing about a single target says how many it will destroy. That depends on what stands further up the line.

So try them all. For each seed, go through the list and count the targets the machine hits. It hits `v` when `v` is at least the seed and the gap `v - seed` divides evenly by `space`. Keep the seed with the highest count. On a tie, keep the smaller seed.

The picture below runs this on the fourth example, with targets 7, 3, 4, 6, 1, 9 and 5 and a step of 3. The arrows are the jumps. Watch seeds 4 and 1: both run along the same path, but 1 starts earlier and destroys more.

<figure data-figure="every-seed"></figure>

It is correct, because every possible seed gets its exact count. But each seed reads the whole list again. With 100,000 targets that is 10 billion checks, so it is O(n²) time and O(1) space. Seeds on the same path keep counting the same targets.

## Group by remainder

Which targets can share a path? Only those a whole number of steps apart. Two numbers are a whole number of steps apart exactly when they leave the same remainder after dividing by `space`.

You can see this by folding the number line. Cut it into rows of `space` numbers and lay them under each other. Now every jump lands one row down, in the same column.

<figure data-figure="fold"></figure>

Each column is a group of its own, and a machine never leaves its column. So no seed can destroy more than its group holds. Count every group in one pass, with a hash map from remainder to count: a table that finds a value by its key.

<figure data-figure="count-columns"></figure>

Now we need the seed. A machine only moves up in value, which is down the column. So only the smallest value of a group destroys the whole group. The best seed is the smallest value of a largest group.

Go through the list a second time. Skip a target whose group isn't a largest one. Of the rest, keep the smallest. In the picture below, two groups tie with 3 targets each. Watch the answer move from 7 to 3 to 1.

<figure data-figure="smallest-top"></figure>

### Why it's correct

No seed beats the size of the largest group. The smallest value of a largest group reaches that size. Any smaller seed in the list belongs to a smaller group, so it destroys fewer. That makes our answer the smallest seed that destroys the most.

The near-miss is to return the first target you meet in a largest group. On `nums = [5, 2, 11, 8]` with a step of 3, all four targets share one group. Seed 5 comes first, but it leaves the 2 standing. The answer is 2.

Targets that share a value are counted one by one. In the first example the two 6s and the 9 make a group of 3.

### Cost

The list is read twice, and each target needs one lookup, which takes constant time on average. That is O(n) time. The map holds at most one count for each target, when all the remainders differ, so it is O(n) space.
