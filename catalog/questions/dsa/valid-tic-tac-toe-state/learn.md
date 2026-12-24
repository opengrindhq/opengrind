## Pattern

Deciding whether a state could be reached, by checking what must be true of it instead of replaying how it was made.

## Key insight

Taking turns leaves X level with O or one ahead. The game stops on a full line, so the player with a line placed the last mark, and that fixes which of the two counts it must be.

## Questions that lead there

1. Show `question`. The board doesn't say in which order the marks came. How could you find out whether any order works?
2. In that search, what must happen when a player fills a line? Show `replay`, then step through it.
3. How many boards does the search take before it can say false?
4. X moves first. After any move, how far apart can the two counts be? Show `turns` once they have said it.
5. X has a full line. Who placed the last mark, and what does that say about the counts?
6. What if O has the line instead? And could both players have one?
7. So what do you need to find out about a board? Show `check-lines`, then step through it. At each found line, ask which cases are ruled out.
8. Could a legal board have two lines for X? Show `two-lines`, then step through it.
9. What does the check cost, compared with replaying the games?

## Traps

- **Counts only.** Ask: "X has a full row and the counts are equal. Write down a game that ends there." Let them run `counts-look-fine`.
- **Refusing two lines of one player.** Ask: "Can one mark finish two lines at once?" Let them run `double-line-finish`.
- **Stopping at the first winner found.** Code that finds X's line and never looks at O's accepts `both-win-x-ahead`. Code that looks at O first accepts `both-win`. Let them run both.
- **Forgetting the count for O's line.** Ask: "O has just won. Can X have more marks?" Let them run `o-wins-x-ahead`.
- **Forgetting the diagonals.** Ask whether a line can run corner to corner. Let them run `diagonal-win-equal`.

## Prerequisites

- Counting characters in strings.
- Listing the eight lines of a 3 by 3 grid by position.
