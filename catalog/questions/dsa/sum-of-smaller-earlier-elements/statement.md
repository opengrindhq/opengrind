You are given a list `resistance`: the resistance of each building in a row, in the order a visitor reaches them.

For each building, add up the resistances of the buildings before it that are strictly less than its own. An earlier building with the same resistance is not added. If several weaker buildings share a resistance, each one is added.

Return the list of sums, one per building, in the same order. Give each sum modulo `1000000007`. A building with nothing weaker before it has the sum 0.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= resistance.length <= 100000`
- `0 <= resistance[i] <= 1000000000`
