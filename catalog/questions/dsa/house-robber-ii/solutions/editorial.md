## Try every set of houses

In a straight row, each house only has to watch the house before it. In a ring, the first and last houses are neighbours too, so the end of the row has to watch its start.

The plain way is to check every set of houses. A set is allowed when no two neighbours are both in it, the first and last houses included. Keep the largest total among the allowed sets.

This is correct, because every possible choice is one of the sets. But each house is either in a set or not, so n houses make 2^n sets, and each takes up to n steps to check. That is O(2^n · n) time. At 100 houses it never finishes. The space is O(1): the set as a row of bits, a total and a flag.

## Two straight-row runs

Without the ring, this is House Robber. Walk the houses once and keep two totals. `take` is the best total if this house is taken, and `skip` the best if it is not. Taking a house adds its money to the old `skip`, since the house before must be skipped. Skipping it keeps the larger of the old two.

The picture below runs that rule on the first example, as if the ends did not touch. Watch which houses the row's best total takes.

<figure data-figure="row-trap"></figure>

The row's best takes both the first house and the last. In the ring they are neighbours, so that choice is not allowed.

The ring adds only one pair of neighbours: the first and last houses. No allowed choice takes both, so every allowed choice leaves out the first house, the last house, or both. Leave out the first house, and the others form a straight row whose ends don't touch. Leave out the last, and the same holds. So run the straight-row rule twice and keep the larger result.

The next picture does this on the same houses. The top rows leave out the first house, the lower rows the last one. Watch the card at the bottom: it keeps the best total of the runs done so far.

<figure data-figure="two-rows"></figure>

Leaving out the first house gives 11, from 9 and 2. Leaving out the last gives 13, from 4 and 9. The answer is 13, and it needs the first house.

### Why nothing is missed

Each run picks only from a row with one end gone. So nothing a run picks can hold both ends, and every total it finds is allowed in the ring. In the other direction, every allowed choice leaves out at least one end, so it is a choice of one of the two rows. A choice that leaves out both ends fits in either run. So the larger of the two runs is the best allowed total.

### The traps

Running the straight row once on all the houses ignores the ring. On `[9, 1, 1, 9]` it takes both 9s for 18, but they touch. The answer is 10.

Running only the row without the first house misses every choice that needs it. On `[2, 7, 9, 3, 1]` that row gives 10, but taking 2 and 9 gives 11.

A single house is its own answer. Both runs would be empty there and give 0, so it is handled before them.

### The cost

Each run reads at most n houses once, and there are two runs. That is O(n) time. The runs keep only `take`, `skip` and `best`, so the space is O(1).
