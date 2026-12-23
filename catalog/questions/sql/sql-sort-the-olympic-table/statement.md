A regional games keeps its results in `national_medals`. Each row is one nation, with its name and how many gold, silver and bronze medals it won. No two rows have the same `nation`. A count can be 0, but it is never NULL.

Return every nation with its three counts, in this order:

- The nation with more golds comes first.
- If golds are equal, the nation with more silvers comes first.
- If golds and silvers are equal, the nation with more bronzes comes first.
- If all three counts are equal, the names decide, from A to Z in plain text order.

Nations with no medals are listed too.

## Output

Four columns, in this order: `nation`, `golds`, `silvers` and `bronzes`. One row for each nation, sorted by the rules above.
