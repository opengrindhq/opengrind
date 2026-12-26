## One scan, then a formula

Numbers leave two at a time, and the two must be different. So the choice of pairs matters: a careless pair can leave equal numbers stuck at the end.

The sure way is to try every choice of pairs and keep the best. But 12 different numbers can already be paired off in 10,395 ways, and each extra pair multiplies that count. A list of 100,000 numbers is out of reach.

A quicker plan is to always pair from the front. The picture below runs it on `[1, 1, 2, 3, 3, 3]`. Watch the 3s.

<figure data-figure="from-front"></figure>

Two 3s are stuck, yet the best answer here is 0. The 3s are hard to remove because they have the most copies. So look at the most common number, and call everything else the others.

### When the copies outnumber the others

The next picture does this for `[1, 2, 2, 2, 2, 2, 3]`.

<figure data-figure="limit"></figure>

**A pair holds at most one copy of the most common number, so every copy needs one of the others to leave with.** Say there are `most` copies among `n` numbers. The others are `n - most`, and they can take away that many copies at best. When `most` is more than half of `n`, the rest stay. That is `most - (n - most)`, or `2 * most - n`.

### When they don't

Now suppose no number fills more than half the list. The picture below takes the list that got stuck, and pairs its two halves.

<figure data-figure="halves"></figure>

Nothing is left, and the same pairing works for every such list. Equal partners would need more than half the list to be equal.

With an odd length, skip the middle number and pair the two sides the same way. Partners are then even further apart, so they still differ. The middle number stays, and no plan can avoid that, because numbers leave in twos. So the answer is `n % 2`: 0 for an even length, 1 for an odd one.

### Counting the copies

We never have to remove anything. We only need `most`, and in a sorted list the copies sit side by side as a run. So one scan finds the longest run. The picture below does it on `[1, 2, 2, 2, 2, 2, 3]`.

<figure data-figure="scan"></figure>

A single number needs no special case. Its one copy is more than half of a list of one, so the formula gives `2 * 1 - 1 = 1`.

### Mistakes to avoid

- **Returning `n % 2` every time.** On `[1, 2, 2, 2, 2, 2, 3]` that gives 1, but three 2s are left.
- **Updating `most` only when a run ends.** On `[4, 4]` the run reaches the end of the list, so it is never counted. The code returns 0 instead of 2.

### Cost

The scan reads each number once, so it takes O(n) time. It keeps only `run` and `most`, so it takes O(1) space.
