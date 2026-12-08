A regional games keeps one row for each nation in `national_medals`. Each row holds a nation name and its three medal counts. `nation` is unique, so each nation has exactly one row. No count is ever NULL.

Return every nation with its gold, silver and bronze counts, in the order a medal table uses. A nation with more golds comes first. Where golds are equal, the nation with more silvers comes first. Where golds and silvers are equal, the nation with more bronzes comes first. Where all three counts are equal, the nation whose name comes first in plain text order, A to Z, comes first. Nations with no medals are listed too.

## Output

Four columns, `nation`, `golds`, `silvers` and `bronzes`, in that order. One row for each nation, in the order given above: golds from most to fewest, then silvers from most to fewest, then bronzes from most to fewest, then nation from A to Z. Two nations can never swap places.
