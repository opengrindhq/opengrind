Friends sit around a closed ring. They are labelled 1 through n going clockwise, and after friend n comes friend 1.

The game is played in rounds:

- A round starts at a friend who is still in the circle. The first round starts at friend 1.
- Count k friends clockwise. The friend the round starts at is the first one counted. The count can wrap around the circle, so a friend can be counted more than once.
- The last friend counted leaves the circle.
- If more than one friend is still in the circle, the next round starts at the closest friend clockwise from the one who just left. Otherwise the game is over.

Given n and k, return the number of the friend who is left in the circle at the end.

## Constraints

- `1 <= k <= n <= 500`
