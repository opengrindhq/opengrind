## Sort the replies, then add up each run

Put the replies in order. Equal replies sit next to each other, so each run of equal values is one reply given by several rabbits. For a run of `c` rabbits that all answer `a`, each of them has `a` other rabbits of the same colour. So their colour group holds `a + 1` rabbits, and the asked ones fill part of it.

A group of `a + 1` can take at most `a + 1` asked rabbits. When `c` is bigger, a second group is needed, and so on. The fewest groups is `c` divided by `a + 1`, rounded up. Each group contributes `a + 1` rabbits, whether or not the asked rabbits fill it, because the rest of the group must be rabbits that were not asked. The total is the sum over all runs. Sorting takes O(n log n) time.

## Count the replies, then add up each group

The same sum needs only the count of each reply, so a hash map does the job in one pass. For each reply `a` with count `c`, add `ceil(c / (a + 1)) * (a + 1)`.

Take the replies `2, 2, 2, 2`. The reply 2 is given 4 times, and each group holds 3. Two groups are needed: 2 times 3 is 6. The first group holds three asked rabbits. The second holds one asked rabbit and two that were not asked.

Take `7, 7, 0`. The reply 7 is given twice, and a group holds 8, so one group of 8 is enough. The reply 0 is given once, and a group of 1 is enough. The total is 9.

The counting takes O(n) time and O(n) space. Each reply is handled once, and the answers are under 1000, so the map has at most 1000 entries.
