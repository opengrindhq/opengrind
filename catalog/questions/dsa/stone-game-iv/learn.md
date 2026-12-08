## Pattern

A two-player game where a position is winning when some move leaves the opponent in a losing position. Decide the small positions first and build up.

## Key insight

A pile is winning exactly when some allowed move leaves a losing pile. So each pile size depends only on smaller sizes, and one pass from small to large settles every size.

## Questions that lead there

1. Which pile is losing for the player to move with no stones left?
2. From a pile of size i, which piles can the next move leave?
3. If one of those is losing for the opponent, what does that make the pile of size i?
4. Does the answer for i depend on anything but smaller piles?
5. How much work does it take to check every move for every size, and can you stop earlier?

## Traps

- **Assuming only one stone can be taken.** The allowed moves are every perfect square. Let them run `trap-single-stones`.
- **Taking the largest square each time.** The biggest move is not always the one that wins. Let them run `trap-largest-square`.
- **Forgetting the empty pile.** It is losing for the player to move, and every winning size depends on it. Let them run `typical-ten`.

## Prerequisites

- Recursion on a game position, and what a base case is.
- Bottom-up dynamic programming: filling a table from small sizes to large.
- Integer square roots, so the squares that fit can be listed without floating point error.
