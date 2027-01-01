You are climbing from the ground to the top of a staircase that is `stairs` steps high. Every move is a jump up of exactly 1, 2 or 3 steps:

- A jump of 1 step costs `cost_one`.
- A jump of 2 steps costs `cost_two`.
- A jump of 3 steps costs `cost_three`.

Call a jump of 2 or 3 steps a long jump. A long jump may not come directly after another long jump. A 1-step jump may follow any jump.

The first jump may be of any size, and the last one must land exactly on the top.

<figure data-figure="question"></figure>

Return the least total cost of a climb from the ground to the top.

## Constraints

- `1 <= stairs <= 100000`
- `0 <= cost_one <= 10000`
- `0 <= cost_two <= 10000`
- `0 <= cost_three <= 10000`
