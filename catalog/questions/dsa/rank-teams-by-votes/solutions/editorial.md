## Recount for every comparison

Sort the teams with a comparison function. To compare two teams, go through every vote and count how many times each team appears at each position. Compare those counts from the first position onwards: the team with more votes at the first difference comes first. If every position ties, put the letters in alphabetical order.

This is correct. But each comparison rebuilds the counts from all the votes, and a sort makes many comparisons, so the same tallies are repeated again and again.

## Tally each position once, then sort

Make one pass over the votes. For each team, keep a count for every position: `counts[team][p]` is the number of votes that put the team at position `p`. This takes O(v · m) time for `v` votes and `m` teams.

Then sort the teams by a key. The key is the tuple of negated counts, in position order, followed by the team letter. Tuples compare entry by entry, so the first position where two teams differ decides their order. Negating makes more votes sort first, and the letter breaks any remaining tie alphabetically.

Sorting costs O(m² · log m), because each comparison reads up to `m` counts. The space for the counts is O(m²).

Walkthrough on the first example, `votes = ["XYZ", "XZY", "YXZ"]`. The counts by position are:

| Team | Position 0 | Position 1 | Position 2 | Sort key |
|---|---|---|---|---|
| X | 2 | 1 | 0 | (−2, −1, 0, "X") |
| Y | 1 | 1 | 1 | (−1, −1, −1, "Y") |
| Z | 0 | 1 | 2 | (0, −1, −2, "Z") |

X has the most first-place votes, so it sorts first. Y and Z differ at position 0, where Y has the vote, so Y comes next. The result is `"XYZ"`.
