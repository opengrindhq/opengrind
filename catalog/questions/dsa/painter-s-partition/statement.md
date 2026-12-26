A crew of `painters` painters has to paint a row of boards. Board `i` is `boards[i]` units long. Every painter takes `unit_time` time units to paint one unit of board.

Each painter paints one run of neighbouring boards, or none at all. Two painters can't share a board. They all start at the same moment, and the job is finished when the last painter finishes.

Find the shortest time in which the whole row can be painted. Return that time modulo `10000003`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= painters <= 1000`
- `1 <= unit_time <= 10^6`
- `1 <= len(boards) <= 10^5`
- `1 <= boards[i] <= 10^6`
