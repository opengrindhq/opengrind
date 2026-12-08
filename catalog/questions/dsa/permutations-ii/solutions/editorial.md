## Build every arrangement, then drop repeats

Generate every ordering of the list. Keep a set of the orderings already seen, and add an ordering to the result only when it is new.

This is correct. With at most eight values there are at most 40,320 orderings, so it is fast here. But it does far more work than needed, since it builds each repeated arrangement several times before throwing it away. In general it is O(n · n!) time and O(n!) space.

## Backtrack, skipping repeats that would repeat a branch

Sort the values, so equal ones sit next to each other. Build an arrangement one position at a time. Keep a `used` flag for each index in the sorted list.

At each position, try each unused index. The one case to skip is an index whose value equals the one just before it, when that earlier copy is not used. Choosing the later copy there would start the same branch the earlier copy already started.

Take `2, 2, 5`, sorted already. At the first position:

- Index 0 (a 2) is chosen first. Its branch gives `2 2 5` and `2 5 2`.
- Index 1 (the second 2) is skipped, because index 0 is equal and unused, so its branch would repeat the one just finished.
- Index 2 (the 5) gives `5 2 2`.

The result is three arrangements, and none is built twice.

This is O(n · n!) time in the worst case, because the output can be that large. The extra space is O(n) for the recursion and the flags, not counting the output. Because the list has at most eight values, the set-based version is also fine here. The skip rule is the one that stops repeated work.
