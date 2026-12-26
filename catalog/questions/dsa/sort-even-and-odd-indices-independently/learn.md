## Pattern

Treat the even positions and the odd positions as two groups. Collect each group, sort it in its own direction, and place the values back.

## Key insight

A value never changes group, so neither group affects the other. What is left is two ordinary sorts. Position `i` then takes the value at place `i / 2`, rounded down, of its own sorted group.

## Questions that lead there

1. Show `question`. Which values may end up at position 0? Can the 5 ever get there?
2. If you cover the odd positions with your hand, what task is left?
3. How would you put one group in order by hand, with swaps only? Show `swap-neighbours`, then step through it.
4. What does that cost when the list gets ten times longer?
5. What would sort a group in fewer comparisons? What do you need to collect first?
6. Show `collect`, then step through it. Before each step, ask which group the value joins.
7. Which way must each group run?
8. Both groups are sorted. Which place of its group does position 3 take? And position 4? Show `place`, then step through it.
9. Could you sort all the values together first? Show `deal-halves`, and ask what the colours say.
10. Which stage costs the most, and how much space do the groups take?

## Traps

- **Sorting both groups the same way.** Ask: "Which way do the odd positions run?" Let them run `odd-direction-trap`.
- **Sorting all the values together.** Ask: "Where did the value at position 2 start?" Let them run `global-deal-trap`.
- **Assuming both groups have the same size.** With an odd number of values, the even group has one more. Let them run `three-values`, and `one-value-high`, where the odd group is empty.

## Prerequisites

- Sorting a list in either direction.
- Telling even positions from odd ones, counting from 0.
