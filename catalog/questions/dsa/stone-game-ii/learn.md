## Pattern

A game where each state is a position in the row plus a limit, and the player to move takes the best share of what is left.

## Key insight

Whatever the player to move takes, the other player then plays the same game from what remains. So the player's share is the stones left from here, minus the most the other player can get from there. That share depends only on the position and the current limit, so each state needs solving once.

## Questions that lead there

1. After your move, who faces the remaining piles, and what does that player collect from them?
2. Which two facts describe the situation at each turn?
3. How many distinct situations can come up?
4. Can you work out the situations near the end of the row first, and build back to the start?
5. How do you express your share using the other player's share?

## Traps

- **Keeping the limit at 1.** Ask: "Does taking more piles early ever change what you may take later?" Let them run `frozen-trap`.
- **Taking the most stones right now.** Ask: "What can the other player do with the piles you leave?" Let them run `greedy-trap`.

## Prerequisites

- Recursion on a sequence of turns.
- Prefix sums, to know how many stones are left.
