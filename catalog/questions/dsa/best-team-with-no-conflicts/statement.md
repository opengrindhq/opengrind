A coach is picking a squad for a tournament. Player `i` has the score `scores[i]` and the age `ages[i]`. The total of a squad is the sum of its players' scores.

Two players **clash** when one is strictly younger than the other and has a strictly higher score. Players of the same age never clash, and neither do players with the same score. A squad may not hold two players who clash.

Return the highest total a squad without a clash can have. A squad may be a single player.

The picture shows the second example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= scores.length <= 1000`
- `ages.length == scores.length`
- `1 <= scores[i] <= 10^6`
- `1 <= ages[i] <= 1000`
