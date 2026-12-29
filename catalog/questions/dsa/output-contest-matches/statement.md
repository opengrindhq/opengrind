`n` teams play a knockout. They are numbered 1 to `n`, and a lower number means a stronger team. `n` is a power of 2.

The contest is played in rounds. At first, each team is a unit of its own. A unit is as strong as its strongest team.

<figure data-figure="question"></figure>

In each round:

- Match the strongest unit left with the weakest unit left. Repeat until every unit has a match.
- Each match becomes one unit in the next round. It holds all the teams of both sides.

The rounds end when one unit is left. Return that unit as a string:

- A single team is written as its number.
- A match is written as `(a,b)`. `a` is the unit with the stronger team, and `b` is the other unit.
- The string has no spaces.

## Constraints

- `n` is a power of 2.
- `2 <= n <= 65536`
