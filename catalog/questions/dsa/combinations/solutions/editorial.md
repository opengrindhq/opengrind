## Scan every subset

One choice is easy to write down. The hard part is listing all of them, with none missed and none listed twice.

Each number is either in a choice or out of it. So a choice is one pattern of ins and outs, and `n` numbers have 2ⁿ patterns. Go through them all and keep the ones that hold exactly `k` numbers.

A counter gives us the patterns for free. Written in binary, each count from 0 to 2ⁿ − 1 is a different row of 0s and 1s. Bit `i` says whether the number `i + 1` is in the subset.

The picture below chooses 2 numbers from 1 to 3. Each step fills one row, and only rows of size 2 are kept.

<figure data-figure="every-subset"></figure>

Nothing is missed, because every subset has its row. Nothing repeats, because no two rows are alike.

Each of the 2ⁿ subsets takes `n` steps to read, so the time is O(n · 2ⁿ). Besides the answer, we hold one pattern at a time, which is O(n) space.

At `n = 20` that is about a million subsets, so this passes. But it does the same work for every `k`. With `k = 20` there is one answer, and it still checks all million.

## Build choices in increasing order

We only want subsets of one size, so build only those. Add one number at a time, until the choice has `k` numbers.

Adding them in any order would build 1, 2 and 2, 1 as two choices. So use one rule: **the next number must be bigger than the last one.** Now each choice can be built in one order only.

A second rule saves the wasted work. Stop when too few numbers are left to finish the choice. If `needed` numbers are still to be added, the next one can be at most `n - needed + 1`.

The picture below chooses 3 numbers from 1 to 4. The brace shows which numbers may come next. Watch the crossed-out boxes: each one could never reach three numbers.

<figure data-figure="in-order"></figure>

After a choice is full, take its last number back out and try the next one. Building a choice and undoing the last step like this is called backtracking.

### Why nothing is missed

Take any correct choice and read it from small to big. The search tries exactly those numbers in that order. The second rule never blocks it, because a correct choice always has enough bigger numbers after each pick.

### Three slips to avoid

The next pick must start at `value + 1`. If it starts at `value`, a number can be used twice. The picture below runs that slip on 2 numbers from 1 to 3.

<figure data-figure="repeated-number"></figure>

The loop must include its last value. Stop one short and `n` is never used. The test `three-all` then returns an empty list.

Save a copy of the choice, not the choice itself. The search empties that list again, so on `three-pick-one` every saved choice would end up empty.

### Cost

There are C(n, k) choices, the number of ways to choose `k` things from `n`. Every box the search builds leads to at least one of them, and each choice has at most `k` boxes above it, counting the empty start. Copying a choice also takes `k` steps. So the time is O(k · C(n, k)).

The answer itself holds that many numbers, so no approach can do better. Besides the answer, the current choice and the open calls go `k` deep, which is O(k) space.

The second rule matters most when `k` is close to `n`. For `n = 20` and `k = 20`, the search builds 21 boxes. Without the rule it builds over a million.
