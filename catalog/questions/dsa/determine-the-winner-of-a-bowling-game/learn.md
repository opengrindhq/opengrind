## Pattern

Go through a list once and score each item from the few items just before it.

## Key insight

A strike doubles only the next two turns, and only for the player who bowled it. So each turn needs at most two checks, the turn before and the one before that. Score each player in one loop, then compare the two totals.

## Questions that lead there

1. Take one player's turns, 10, 10, 4, 5, 6. What does each turn score, and why? Show `reach`, then step through it.
2. Both turns before the third turn are strikes. How many times is it doubled? Stay on `reach`, third turn.
3. Why does the fifth turn score a plain 6? Which earlier turns did you need to check? Stay on `reach`, last turn.
4. The first turn has nothing before it. What must the code check before it reads an earlier turn?
5. How do you turn one player's scoring into an answer about two players? Show `both`, then step through it.
6. What goes wrong if you check only the turn before? Show `one-back`, then step to player 1's third turn.
7. What should come back when the two totals are equal?

## Traps

- **Checking only the turn just before.** Ask: "Does a strike two turns back still double the turn?" Let them run `two-turns-back-trap`. The strike is hidden behind a turn of 0 pins.
- **Calling a tie a win.** Ask: "What should the answer be when the totals are equal?" Let them run `draw-trap`, where both players score 3.
- **Doubling a strike on its own turn.** Ask: "Does a strike double itself?" Let them run `lone-strike`. Player 1 scores 10, not 20, so player 2 wins with 12.

## Prerequisites

- A loop with a position, and reading earlier items of a list.
- Comparing two totals and choosing one of three answers.
