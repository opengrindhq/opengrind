## Scan the cuisine

For `highest_rated`, walk every food in the cuisine and keep the best. A higher rating wins, and on a tie the smaller name wins. A change just overwrites one rating, so it costs O(1).

This is correct. A question costs O(m), where m is the number of foods in that cuisine. With 20,000 foods in one cuisine and 20,000 calls, that is far too slow. O(n) space.

## One ordering per cuisine, with out-of-date entries skipped

Give each cuisine its own ordering of `(rating, name)` entries, best first, built once from the starting ratings. A change adds a new entry for that food and leaves the old one where it is. A question looks at the top entry. If that entry's rating is not the food's current rating, it is out of date, so drop it and look at the next one. The first current entry gives the answer.

On the first example, `tofu` is asian at 4, `pho` is asian at 6, and `paella` is spanish at 6. The asian ordering starts with `pho` (6) above `tofu` (4). Then `tofu` changes to 9, which adds a `tofu` entry at 9 above both. The question checks the top: `tofu` at 9 matches its current rating, so `tofu` is the answer. The old `tofu` entry at 4 stays below and is never needed.

A change costs O(log n). A question costs O(log n) amortized, because each entry is dropped at most once, and the entries come from the starting foods and from the changes. Space is O(n + c), where c is the number of changes.
