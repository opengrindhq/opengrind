## Sum every pair of runs

One good run is easy to find. The trouble is choosing two at once: the best run of each length may want the same positions.

The simplest way is to try every pair. Pick a start for the run of length `first_len` and a start for the run of length `second_len`. If they share no position, add up both runs and keep the largest total.

The picture below walks the first example, `nums = [2, 7, 1, 3, 8]` with lengths 1 and 2. The grid has a cell for every pair of starts, and each step fills one row.

<figure data-figure="every-pair"></figure>

No allowed pair is skipped, so the answer is right. But there are up to about n² pairs, and each one adds up `first_len + second_len` numbers again. The time is O(n² × (first_len + second_len)). The space is O(1).

## Prefix sums and a left-to-right sweep

Fix the run that comes later. It adds the same amount whichever earlier run we choose. So its best partner is simply the largest run that ends before it starts.

<figure data-figure="fixed-later"></figure>

Now move the later run one place to the right. Every earlier run we had is still allowed, and one new run joins them. So we compare that new run with the best one kept, and never look back at the rest.

### Adding up a run in one step

We also want each run's sum without adding its numbers again. Keep running totals, called prefix sums: `prefix[i]` is the sum of the first `i` numbers. A run's sum is then the total at its end minus the total just before it.

<figure data-figure="running-totals"></figure>

### The sweep

Let the later run start at `s`. At each `s`, do three things:

1. Take the run that ends just before `s`. Keep it if it beats the best earlier run.
2. Add the later run to that best earlier run.
3. Keep the total if it is the largest so far.

Either length may come first, so sweep twice, once for each order. In the picture below, watch the blue run: it changes only when a larger one has ended. Each step adds up one pair and crosses out the later run's other partners.

<figure data-figure="sweep"></figure>

Brute force added up all twelve pairs. The sweep adds up six, and rules out the other six without adding them.

### Why nothing is missed

In any allowed pair, one run comes later. The sweep for that order reaches this later run and pairs it with the largest run before it. That total is at least as large as the pair's own.

Both orders are needed. On `nums = [8, 0, 0, 5, 5]` with `first_len = 2` and `second_len = 1`, the best pair takes the single 8 first. Code that only puts the length-2 run first returns 13, but the answer is 18.

<figure data-figure="one-order"></figure>

Runs may also touch. On `[4, 4, 4, 4]` with both lengths 2, the two runs fill the list and the answer is 16. Code that leaves a gap between them finds no pair at all.

### Cost

Building the prefix sums takes one pass, and each order takes one more. Every step is constant work, so the time is O(n). The prefix sums hold `n + 1` numbers, so the space is O(n).
