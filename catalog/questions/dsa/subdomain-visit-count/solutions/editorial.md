## Scan the list for each name

Go through the records in order. Split each domain at its dots, and take each trailing piece as a name: for `a.b.c`, the names are `a.b.c`, `b.c` and `c`. For each name, scan a list of totals found so far. Add the count to a match, or append a new total when there is none.

The list holds at most a few hundred names for 100 records, so this is correct and fast enough at these limits. Each name costs a scan of the list, so it is O(n^2) work over the records and their parts.

## Tally each trailing name in a hash map

The same walk works with a hash map from name to total. A lookup or an update takes one step on average, so each trailing name costs constant work, and the whole pass takes time proportional to the number of characters in the input. The answer is just the map's contents, one line per name.

Walk through example 2, `4 red.tea`, `2 blue.tea`, `1 tea.org`. The first record adds 4 to `red.tea` and to `tea`. The second adds 2 to `blue.tea` and to `tea`, which is now 6. The third adds 1 to `tea.org` and to `org`. The map holds red.tea 4, blue.tea 2, tea 6, tea.org 1 and org 1. The records can come back in any order, so the output is that map, one line for each entry.
