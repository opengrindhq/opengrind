There are N bays in a line, with indices 0 to N-1. Bay i holds `packages[i]` units and has bay number i + 1.

A robot starts at bay 0 or at bay N-1, and you choose which. It makes exactly one trip for each unit, and each trip picks up one unit from a bay. A trip passes over every bay between its start and its target.

The cost of a trip is the bay number of the furthest bay it reaches, plus 1 for the unit it carries. The furthest bay is the one with the largest index among the bays the trip reaches.

Return the least total cost to collect every unit.

## Constraints

- `1 <= packages.length <= 100000`
- `0 <= packages[i] <= 100`
