## Pattern

Recursion on a small state with stored answers: the size of the row and the places of the two chosen players.

## Key insight

The other players' names don't matter. Each winner only pushes our two back: both of them, only the second, or neither.

## Questions that lead there

1. Show `question`. Which games have a winner we already know? Which can go either way?
2. How would you find both rounds with no cleverness at all? Show `every-result`, then step through it.
3. Three branches ended in the same row. What did we do with each of them?
4. Swap the names of two other players. Does the answer change? So what do we need to keep about a row?
5. What decides a chosen player's place in the next row?
6. Say the winner of a game stood in front of both our players. What happens to their places? What if the winner stood between them, or behind both?
7. A game between two others can go two ways. What does that do to the list of places? Show `pushes`, then step through the first round.
8. What do we do with each pair of places in the list? How many rounds do we add?
9. Can the same size and places come up twice? Show `places`, then step through it.

## Traps

- **Forgetting the middle player.** They go on without a game, so they can still push. Let them run `seven-players`.
- **Pushing only the first player.** A winner in front of both pushes both. Ask where the second one stands. Let them run `ten-players`.
- **Playing two fixed tournaments.** Ask whether every open game must go the same way. Let them run `trap-tournament`.
- **Leaving the winners in game order.** In the version that keeps whole rows, the next row must be in the original order. Let them run `example-1`.

## Prerequisites

- Recursion, and storing answers so a repeated call costs nothing.
- Counting positions from both ends of a row.
