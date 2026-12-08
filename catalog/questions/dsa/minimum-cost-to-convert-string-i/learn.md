## Pattern

Shortest paths between a few nodes, then a sum over the positions.

## Key insight

The letters are the only thing that matters, and there are only 26 of them. Each position's cost is the cheapest chain between its two letters, so one table of those chains answers every position.

## Questions that lead there

1. Does one position's cost depend on another position's?
2. Can a letter reach another through a chain of changes? Give an example.
3. How many letters are there? How many pairs of letters?
4. If you knew the cheapest chain from each letter to each other letter, how would the positions be counted?
5. How would you build that table without searching again for every position?
6. What if one position can't be changed at all?

## Traps

- **Using only single changes.** Ask: "There is no change from a straight to c. Is there still a way to get there?" Let them run `chain-three`.
- **Reading the changes backwards.** Ask which way the change from b to a runs. Let them run `reversed-only`.
- **Skipping a position that can't be changed.** Ask what the answer is when one position is impossible. Let them run `skip-unreachable`.

## Prerequisites

- Shortest paths on a small weighted graph, from the idea of relaxing an edge.
- Summing a table lookup over the characters of two strings.
