A coach is picking a squad for a tournament. Player `i` has a score `scores[i]` and an age `ages[i]`. The total score of a squad is the sum of its players' scores.

Take two players of different ages. If the one who is younger has a score that is strictly larger than the other's, the pair is a clash, and a squad may hold no clashing pair. Two players of the same age never clash, whatever their scores are.

Return the highest total score that a squad without any clash can have. A squad may consist of a single player.

## Constraints

- `1 <= scores.length <= 1000`
- `ages.length == scores.length`
- `1 <= scores[i] <= 10^6`
- `1 <= ages[i] <= 1000`
