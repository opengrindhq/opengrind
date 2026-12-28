Voters stand in a row, numbered from 0 on the left. The string `queue` holds one character for each voter:

- `A`: a supporter of candidate A
- `B`: a supporter of candidate B
- `-`: a neutral voter

<figure data-figure="question"></figure>

Every second, all supporters move at the same time. Each A supporter moves one place left, and each B supporter moves one place right. They pass over other voters and each other, and walk off the end of the row.

A neutral voter goes to the first supporter that reaches its position. If an A and a B reach it in the same second, it stays neutral for good. If no supporter ever reaches it, it stays neutral too. A voter that has been decided never changes, and it doesn't start moving.

At the end, count the voters on each side, with the original supporters included. Return `A` if A has more, `B` if B has more, or `TIE` if the counts are equal.

## Constraints

- `1 <= queue.length <= 100000`
- `queue` contains only the characters `-`, `A` and `B`
