## Pattern

Counting in one pass: read each item once, add it to the total of its group, and compare the totals at the end.

## Key insight

Which game a team won does not matter, only how many. Each game adds to exactly one total, so one number per team is all we need to keep.

## Questions that lead there

1. Show `question`. Without writing any code, how would you find out who won more?
2. Strike out one A win and one B win together. What happens to the lead?
3. What does it mean when an A win finds no B win left to strike out? Show `cancel`, then step through it.
4. Look at the grey cells in the grid. What is being done again and again?
5. Does it matter which B win an A win is paired with?
6. So what is the least we need to remember about the games already read?
7. Show `tally`, then step through it. At the last step, where are the pairs from before, and what is the green part?
8. How many times is each game read now?

## Traps

- **Trusting the last game.** Ask what one game says about the whole series. Let them run `last-game-trap`.
- **Trusting the first game.** An early win is only one win. Let them run `first-game-trap`.
- **Stopping at a lead of two.** Ask whether the other team can still catch up. Let them run `first-game-trap-2`.

## Prerequisites

- Looping over a list once.
- An `if` with two branches.
