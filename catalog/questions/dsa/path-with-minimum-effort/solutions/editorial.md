## Search the limit, then flood

The effort of a route is its largest step, so the question becomes: what is the smallest limit that still lets you reach the bottom-right corner, moving only across steps no bigger than the limit?

For one limit, the check is a flood. Start at the top-left cell and visit every neighbour whose height differs from the current cell by no more than the limit. If the bottom-right cell is reached, the limit works.

A limit that works also works for any bigger limit. So the answers "yes" and "no" change only once as the limit grows, and binary search finds the switch. The smallest possible answer is 0. The largest is the biggest height minus the smallest height, since every route can be that bad.

Each flood visits every cell once, and the search runs about log of the height range times: O(R·C·log(maxH)) time and O(R·C) space.

On the first example, `[[1, 2], [4, 1]]`, the search range is 0 to 3:

| Low | High | Limit tried | Corner reached? | New range |
|---|---|---|---|---|
| 0 | 3 | 1 | yes, 1 then 2 then 1 | 0 to 1 |
| 0 | 1 | 0 | no, both neighbours of 1 are too far | 1 to 1 |

The answer is 1.
