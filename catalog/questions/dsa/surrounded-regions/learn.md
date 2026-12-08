## Pattern

Start a search from the places where a region can escape, and treat everything the search cannot reach as trapped.

## Key insight

Whether a region is captured depends on one fact: can it reach the edge of the grid? A search that starts from every O cell on the border marks all the regions that can escape, in one pass. Whatever stays unmarked is enclosed.

## Questions that lead there

1. Which O cells could never be surrounded? Where are they?
2. If a region touches the edge, what happens to it no matter what surrounds the rest?
3. How many searches would you need if you searched each region on its own? Is there a cheaper way to cover them all?
4. Where does a search have to start so that it reaches every region that can escape?
5. After the search, how do you tell a marked cell from one that was never reached?

## Traps

- **Checking the four sides of each O.** Ask: "Does an O with an O neighbour count as surrounded?" Let them run `pair-trap`.
- **Forgetting the bottom edge.** Ask: "Is the bottom row an edge too?" Let them run `bottom-edge-trap`.
- **Losing the edge regions.** When the search marks cells, they have to go back to O at the end. Ask what happens to a marked cell at the end. Let them run `ring-touching-edge`.

## Prerequisites

- Grid neighbours: up, down, left and right.
- Searching a grid with a stack or a queue.
