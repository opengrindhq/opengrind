## Pattern

Simulation: handle each unit with a short local search, and let the state change between units.

## Key insight

Each unit only needs the lowest column it can reach on each side. The levels already include the water placed so far, so the same search gives the right answer after many units.

## Questions that lead there

1. If you drop one unit at column `k`, what is the first thing it looks at?
2. When does it keep moving left? When does it stop?
3. Why must the search use levels instead of ground heights?
4. What if both sides would take the unit down? Which does the rule choose?
5. How many units are there, and how much work does one unit take?

## Traps

- **Next column only.** Ask: "What if the lower column is two steps away?" Let them run `far-basin`.
- **Ground heights only.** Ask: "Does a column that has filled up still look like the lowest?" Let them run `water-on-water`.
- **Right before left.** Ask: "Which side does the rule pick when both fall?" Let them run `both-sides`.

## Prerequisites

- Loops with index arithmetic on arrays.
- Reading a rule carefully and turning it into an order of checks.
