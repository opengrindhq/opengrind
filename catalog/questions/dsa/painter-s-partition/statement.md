A crew of `painters` painters must paint a row of `boards` boards. Board `i` is `boards[i]` units long. Every painter works at the same speed, and it takes `unit_time` time units to paint one unit of board.

Each painter paints one run of neighbouring boards. No board can be shared between two painters. The job is finished when the last painter finishes.

Return the smallest time in which all the boards can be painted, taken modulo `10000003`.

## Constraints

- `1 <= painters <= 1000`
- `1 <= unit_time <= 10^6`
- `1 <= len(boards) <= 10^5`
- `1 <= boards[i] <= 10^6`
