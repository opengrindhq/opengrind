## Check every subset

Whether a number is worth taking depends on what else you take. No number can be judged alone.

A tempting rule is to go from the largest number down and take each one that fits. The picture below runs it on `[5, 4, 4]` with a limit of 8.

<figure data-figure="greedy"></figure>

Taking the 5 blocked a better pair, and the rule never looks back. To be sure of the answer, we have to compare subsets.

The simplest way is to try them all. Each number is either taken or left out. Add up each subset, and keep the largest sum that is not over `k`.

<figure data-figure="every-subset"></figure>

This is correct, because no subset is skipped. But each new number doubles the count, so 40 numbers have 2^40 subsets, over a trillion.

Adding up one subset takes up to `n` steps. So the time is O(2^n × n), which is far too slow. The space is O(1).

## Split in two and match

Forty numbers have too many subsets, but 20 numbers have only 2^20, about a million. So cut the array into a left half and a right half.

Any subset takes some numbers from the left half and some from the right. Its sum is therefore one left sum plus one right sum. If we list the sums of each half, we can build every subset's sum from the two lists.

### List the sums of each half

Start each half with one sum, 0, for taking nothing. Then go through its numbers. Each number adds a copy of every sum so far, with that number added. The picture below does this for the fourth example.

<figure data-figure="half-sums"></figure>

A sum over `k` is dropped at once. The numbers are never negative, so it can't come back under the limit.

### Find the best partner for each left sum

Trying every left sum with every right sum would be all the subsets again. For each left sum, we only need the largest right sum that still fits.

Sorting makes that quick. Take the left sums from smallest to largest, and start with the largest right sum. If a pair is over `k`, that right sum is also too big for every later left sum. So we drop it and never come back to it.

Watch how each step settles a whole row, and how a red column stays red.

<figure data-figure="walk"></figure>

The best total, 19, is the left sum 10 plus the right sum 9: the numbers 8, 2 and 9. The totals can fall before they rise again, as 17 did here. So keep the best one seen, not the last.

Splitting the input in two and joining the results like this is called **meet in the middle**. Walking one list up and the other down is the **two pointers** technique.

### Why nothing is missed

Every subset within the limit is one cell of the grid. A red cell is over the limit. A crossed cell is no larger than the total written in its row. So the largest allowed total is always one we wrote down.

The 0 in each list matters. It lets the answer come from one half alone. In the test `example-2`, `[4, 4, 4]` with a limit of 7, the answer is a single 4. Without the 0, we would be forced to take a number from each half, and nothing would fit.

A total equal to `k` is allowed, so drop a right sum only when the total is over `k`. In the first example, the answer is exactly the limit, 11.

### Cost

Each half has at most about 2^(n/2) sums. Listing them takes O(2^(n/2)) time, and sorting them takes O(2^(n/2) × n). The walk passes each list once. So the total time is O(2^(n/2) × n).

Both lists are stored, which takes O(2^(n/2)) space. For 40 numbers that is about two million sums in place of a trillion subsets.
