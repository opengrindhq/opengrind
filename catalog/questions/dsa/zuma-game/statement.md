Picture a row of colored balls laid out on a board. Every ball is one of five colors, coded as `R` for red, `Y` for yellow, `B` for blue, `G` for green and `W` for white. Besides the row, you carry extra balls in your hand.

On a turn, take one ball from your hand and insert it into the row, in any gap between two balls or at either end. Then, while the row has three or more balls of one color in a row, take that run away. Taking a run can bring balls that were apart next to each other, so keep taking runs away until none of three or more remains.

Once the row is empty, the board is cleared. Return the fewest balls you must insert from your hand to clear the board, or `-1` if the hand cannot clear it.

The row you start with has no run of three or more balls of one color.

## Constraints

- `1 <= board.length <= 16`
- `1 <= hand.length <= 5`
- `board` and `hand` use only the characters `R`, `Y`, `B`, `G` and `W`.
- `board` has no run of three or more balls of one color at the start.
