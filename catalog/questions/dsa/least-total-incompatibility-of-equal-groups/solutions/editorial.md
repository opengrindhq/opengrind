## Deal the values out one by one

Close values are cheap together, but equal values must be kept apart. A group that looks cheap can leave bad partners for the rest, so no single group is clearly right.

The safe way is to try every split. Take the values from left to right, and hand each one to every group that has room and no equal value. When all are dealt, add up each group's largest minus smallest, its spread. Keep the least total.

The picture below deals out the first example, `[4, 3, 1, 2]` into two groups. Watch the lower half of the rows.

<figure data-figure="every-deal"></figure>

It is correct, because no split is skipped. But each split turns up once for every order of its groups, `k!` times in all. Each value has up to `k` groups to go to, so this takes O(n · k^n) time. The recursion and the groups take O(n) space. On `doubled-sixteen`, 16 values in 4 groups, it runs out of time.

## Fill groups over sets of used positions

Two changes remove the waste.

**Settle the first free value's group next.** The first value still free has to be in some group. So build that group now, and try every choice of partners for it. Each split is then built in one order only.

**Keep one total for each set of taken values.** Take four values as two pairs. There may be several ways to pair them, at different totals. But the same values are left each time, so the rest of the work is the same too. Only the least total can lead to the best answer.

The picture below runs this on the fourth example, `[1, 3, 4, 1, 2, 4]` into three pairs. Each row is one set of four taken values. Watch the sums that meet in a row: only the least goes on.

<figure data-figure="taken-sets"></figure>

### Storing a set as a number

Two values can be equal, so we track positions, not values. Give each position one bit, and set it to 1 when that position is taken. A whole set then fits in one integer, called a bitmask. Zero means nothing is taken, and all ones means everything is.

Closing a group only turns bits on, so the number grows. We go through the numbers from 0 upwards, and every way into a set comes from a smaller number. That makes its total final before we build on it. This is why the picture sometimes finishes a row while some columns are still blank: none of them leads there.

This is dynamic programming over subsets, or bitmask DP. The cost of every allowed group is worked out once, before the loop. A group with two equal values never gets a cost, so it is never used.

### Why nothing is missed

Take any allowed split. Start with the group of its first value, then the group of the first value still free, and so on. That is a path the loop follows, from the empty set to the full one. A total is dropped only when one at least as small stands at the same set, and that one can be finished in the same way.

If nothing reaches the full set, its total is still infinity. That means no split obeys the rules, so return `-1`, as in the third example.

Sorting and cutting into blocks looks tempting, but it fails on `repeat-trap`. There `[1, 1, 2, 3]` puts both 1s in the first block, so it gives up with `-1`. The answer is 3, from {1, 2} and {1, 3}.

### Cost

There are `2^n` sets, and each tries at most `C(n, n/k)` groups, the ways to choose one group's positions. That is O(2^n · C(n, n/k)) time. For 16 values there are 65,536 sets, and most are skipped at once, because only sets made of whole groups are ever reached. One total for each set takes O(2^n) space.
