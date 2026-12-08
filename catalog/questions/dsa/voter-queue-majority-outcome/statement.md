Voters stand in a single row, numbered from 0 on the left. Each voter is `-` (neutral), `A` (a supporter of candidate A) or `B` (a supporter of candidate B). The row is given as a string `queue`.

Every second, each A supporter moves one place to the left and each B supporter moves one place to the right, all at the same time. Supporters can pass over voters and over each other, and nobody is blocked.

A neutral voter is won by whichever supporter reaches it first. The A supporter that counts is the nearest one standing to its right, and it needs as many seconds as the distance between them. The B supporter that counts is the nearest one standing to its left, and it needs the same. If only one side has a supporter, that side reaches the voter. If both arrive at the same moment, or neither side has a supporter, the voter stays neutral. Only the original supporters move; a voter who has been won does not move on.

Return the outcome once every neutral voter has been decided: `A` if there are more A voters than B voters, `B` if there are more B voters, and `TIE` if the two counts are equal.

## Constraints

- `1 <= queue.length <= 100000`
- `queue` contains only the characters `-`, `A` and `B`
