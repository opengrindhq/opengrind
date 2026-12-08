## Pattern

Try a choice, follow it through, and take it back when it leads nowhere.

## Key insight

Each blank has only a few digits that fit. Try them one at a time. When a blank has none left, undo the choice that led there and try the next one. Filling the blank with the fewest options first keeps the number of choices small.

## Questions that lead there

1. For one blank, which digits does its row rule out? Its column? Its 3 by 3 box?
2. When a blank has two digits that fit, does the choice matter?
3. Can a choice that looks fine now leave some later blank with no digit at all?
4. What do you have to remember so that you can take a choice back?
5. Which blank should you fill first, so that a dead end shows up sooner?

## Traps

- **Forgetting the boxes.** A digit can be free in its row and column and still clash in its box. Let them run `box-only-trap`.
- **Never going back.** Taking the first digit that fits can paint the board into a corner. Let them run `dead-end-trap`.

## Prerequisites

- Recursion, and what happens to a change on the way back up.
- Using a bit set to hold which digits are already in use.
