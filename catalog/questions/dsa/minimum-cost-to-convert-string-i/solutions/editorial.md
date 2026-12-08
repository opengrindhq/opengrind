## Fresh search for every position

Treat the 26 letters as points and the changes as weighted arrows. For each position, run a shortest-path search from its source letter, and read off the cost to reach its target letter. Add those costs up, and return -1 if a target is unreachable.

This is correct, but it repeats the same search for every position that uses the same pair of letters. With up to 100,000 positions and 2,000 changes, the total is O(n · (26 log 26 + m)) time. It is a good first idea to say out loud, and too slow at the largest sizes.

## Relax from each letter

Build the answer for each starting letter once. For a start letter, keep relaxing every change, the way Bellman-Ford does, until no cost drops. Do this for all 26 letters to fill a 26 by 26 table. Each position then becomes a single lookup.

Filling the table takes O(26 · 26 · m) time and O(26² + m) space. That is small, so this version is fast enough at the limits.

## Cheapest chain between every pair of letters

Floyd-Warshall builds the same table with less work. Start with the direct change costs, zero on the diagonal, and infinity where no change exists. Then let each letter k take a turn as a stop: for every pair i and j, keep the cheaper of the current cost and the cost of going from i to k and then from k to j.

After all 26 letters have had a turn, the table holds the cheapest chain for every pair. Building it takes O(26³) time, whatever the number of changes, and each position is a lookup. Space is O(26² + n).

Walk through `source = "abc"`, `target = "bcd"` with changes a to b for 1, b to c for 2, c to d for 3, and a to d for 10. The direct table has a to c unreachable. After stop b, a to c costs 3. After stop c, a to d improves from 10 to 6, going a to b to c to d. The positions then cost 1, 2 and 3, for a total of 6.
