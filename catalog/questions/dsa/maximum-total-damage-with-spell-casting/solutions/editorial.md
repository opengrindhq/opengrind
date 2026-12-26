## Try every set of damages

One cast can rule out several other spells. So a big group of spells can cost more than it brings.

Start with what is free. Two spells of equal damage never clash, so once we cast one, we may as well cast them all. Each different damage becomes a group with one total.

A tempting rule is to cast the group with the largest total first. The picture below runs it on `[5, 6, 8, 6]`.

<figure data-figure="largest-group"></figure>

So let's try everything instead. The next picture goes through every set of damages from the same list. Watch for the crossed-out totals.

<figure data-figure="every-set"></figure>

This is correct, because no set is left out. But each extra damage doubles the number of sets. With `d` different damages that takes O(n + 2^d × d) time and O(d) space. Even 40 damages make a trillion sets, and there can be 100,000.

## Look back at every earlier damage

Put the damages in ascending order and decide them one at a time. For each damage there are two choices:

- **Skip it.** The best total stays what it was one damage back.
- **Cast it.** Add its total to the best total from the earlier damages that fit. A damage fits if it is lower by three or more.

The picture below does this for `[10, 12, 13, 13, 13]`. Watch which boxes turn green for 13.

<figure data-figure="look-back"></figure>

Building each answer from smaller answers we kept is called dynamic programming. The sets are gone, but each damage still checks all the ones before it. For 100,000 damages that is about five billion checks: O(n + d²) time, with O(d) space.

## Binary search for the last damage that fits

Do we need to check every earlier damage? The picture below looks at what the green boxes have in common.

<figure data-figure="one-box"></figure>

The damages that fit are always the first few, and the last of their boxes is the best one. So we only need to know how many fit. The damages are sorted, so binary search finds that number `j`: each look halves the places left. For 100,000 damages that is about 17 looks.

Let `best[i]` be the best total using the first `i` damages. Then `best[i]` is the larger of `best[i - 1]` (skip) and `best[j]` plus the group's total (cast). The last picture returns to the list that broke the tempting rule.

<figure data-figure="cast-or-skip"></figure>

### Why nothing is missed

The best set either has damage `i` or it doesn't. If it doesn't, `best[i - 1]` covers it. If it does, every other damage in it must be among the first `j`, and `best[j]` is the most those can make.

### The traps

A gap of two is still a clash. On `[1, 3]` the answer is 3. Code that only rules out damages one apart returns 4.

A gap of three is not a clash. Search for damages up to and including `v - 3`. On `[1, 4, 7]` all three fit, for 12. Leaving out `v - 3` itself gives 8.

Totals can reach 10^14, so C++ and Java need a 64-bit integer.

### Cost

Adding up the groups takes O(n) time with a hash map. Sorting `d` damages and searching once for each takes O(d log d). The total is O(n + d log d) time, and the groups and boxes take O(d) space.
