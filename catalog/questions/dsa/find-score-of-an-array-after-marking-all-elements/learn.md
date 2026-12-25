## Pattern

Sort once, then walk: line up the positions from smallest value to largest, and skip the ones already marked.

## Key insight

Values never change, and a mark never comes off. So one line from smallest to largest serves every round. Every position the walk has passed is marked, so the next unmarked one it reaches holds the smallest unmarked value. That is the rule's next pick.

## Questions that lead there

1. Show `question`. Which value is picked first, and which positions does that pick mark?
2. How would you follow the rule exactly as written? Show `every-round`, then step through it. How many positions does the second round look at, and how many of those were already marked?
3. What stays the same from one round to the next? Can a value change, or a mark come off?
4. If the values stood in line from smallest to largest, what would you do with each one you met?
5. Show `one-walk`, then step through it. What colour is never behind the arrow, and what does that tell you about the next unmarked value?
6. When two values are equal, which stands first in line? Show `tie`, then step through it. Then show `wrong-tie`: which value was lost?
7. Which positions must a pick mark? Show `no-left`, then step through it.
8. What does lining up the values cost, and what does the walk cost?

## Traps

- **Forgetting the left neighbour.** Ask: "Could the position on the left still be waiting further along the line?" Let them run `trap-left-neighbour`.
- **Putting the later position first on a tie.** Ask: "Which of two equal values does the rule pick?" Let them run `tie-left-first`.
- **Marking past the ends.** Ask: "What stands to the left of the first position?" In Python, let them run `tie-left-first`. Without a check on the left, position -1 wraps round and marks the 9. Without one on the right, the code stops with an error.
- **A score that is too large for 32 bits.** Ask: "How large can the score be with 100,000 values?" In C++ or Java, let them run `full-max`.

## Prerequisites

- Sorting positions by the values they hold.
- Keeping one true-or-false mark for each position.
- Working out how long a loop inside a loop takes.
