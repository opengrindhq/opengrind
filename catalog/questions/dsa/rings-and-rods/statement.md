Ten rods stand in a row, numbered from 0 to 9. Some rings have been slipped onto them. Each ring has one color: red (`R`), green (`G`) or blue (`B`).

The placements arrive as one string. Each ring takes two characters: its color first, then the digit of the rod it sits on. For example, `R3G2B1` describes three rings: a red ring on rod 3, a green ring on rod 2, and a blue ring on rod 1. A rod can hold several rings, even of the same color.

<figure data-figure="question"></figure>

Return the number of rods that carry a ring of each of the three colors.

## Constraints

- The string has length `2 * n`, where `n` is the number of rings.
- `1 <= n <= 100`
- Counting positions from 0, characters at even positions are `R`, `G` or `B`.
- Characters at odd positions are digits from `0` to `9`.
