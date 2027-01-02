## Try every way to hand out the targets

One raised number can serve several targets. So picking the cheapest number for each target, one target at a time, can pay too much.

Think of it as handing out the targets. In any finished plan, every target has a number that serves it. So we can try every way to give each target to one number.

A number that gets one target moves up to the next multiple of it. A number that gets 2 and 5 must stop at a multiple of both. The multiples of both are 10, 20, 30 and so on: the multiples of 10. That 10 is the least common multiple (LCM) of 2 and 5, the smallest number both divide.

The picture below hands out the targets of the third example. Watch what 7 pays when it takes the second target too.

<figure data-figure="every-way"></figure>

Nothing is missed, because the best plan is one of these ways. But `n` numbers and `k` targets give nᵏ ways. With 50,000 numbers and 4 targets, that is about 6 billion billion. The time is O(nᵏ). The space is O(n + k), for what each number must be a multiple of and the calls in progress.

## Dynamic programming over the targets served so far

Most of those ways repeat each other. Suppose two plans have used the same numbers so far and served the same targets. The numbers still to come can finish either plan in the same ways. So only the cheaper one matters.

That means we can go through the numbers once, and remember one value for each set of targets served: the fewest moves that reach it. Four targets have only 16 sets.

For each number, we do this:

1. Work out its cost for every group of targets: the moves up to the next multiple of the group's LCM.
2. From each set already reached, let the number take any group of targets not in that set.
3. Write the total in the box for the two together, if it is smaller than what is there.

A number may also serve nothing, so its new boxes start as a copy of the old ones.

The picture below runs this on the same example. Watch the arrows: each one starts in the row from before this number, and lands in the row after it.

<figure data-figure="every-set"></figure>

In code, a set of targets is a number whose bits say which targets are in it. With targets 2 and 5, binary `01` is the 2, `10` is the 5, and `11` is both. This is called bitmask dynamic programming.

### Why it's correct

In the best plan, give each target to one number that serves it. Each number then has one group, and no target is in two groups. The number ends on a multiple of its group's LCM, and we charge it the fewest moves to one. The loop tries that group for that number, so it finds a plan at least as cheap.

The two rows matter. A number ends up at one value, so it takes one group. If we wrote into the row we read from, a number could take one group, then another, as if it stopped at both values. On `nums = [14, 3, 22, 8, 17, 6]` and `target = [5, 6, 7]`, 14 would serve 7 as it is and also become 15 to serve 5. That mistake returns 1, but the answer is 2.

### Cost

Each target is in one of three places: already served, taken by this number, or still waiting. So there are 3ᵏ pairs of a set and a group to look at for each number, at most 81. The time is O(n × 3ᵏ), about 4 million steps for 50,000 numbers. The space is O(2ᵏ): a few lists of at most 16 values.
