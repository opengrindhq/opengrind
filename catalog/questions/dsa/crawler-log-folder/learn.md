## Pattern

A running count over one pass that never drops below zero.

## Key insight

Only the depth matters, not the names. A name adds one, an up move takes one away unless the user is in the main folder, and a stay-put move changes nothing. The way back is one up move for each level.

## Questions that lead there

1. Show `question`. Make the first four moves yourself. Which folder is the user in, and what is its parent?
2. How many moves back to the main folder from there? Which kind of move would you use?
3. Would that number change if the folders had other names?
4. So what one number do you carry along? Show `walk`, and step to the first up move.
5. The next move is up again, but the user is in the main folder. What happens to the number? Step on and check.
6. What does the stay-put move do to it? Step through the rest.
7. At the end, why can't fewer moves get the user back?
8. What if the code takes one away on every up move? Show `above-main`, then step through it.
9. The slip ends on 0, not on a negative number. So where must the check go?

## Traps

- **Going above the main folder.** Ask what the parent of the main folder is. Let them run `root-trap`.
- **Fixing a negative count only at the end.** Ask what the count is after an up move and then a name. Let them run `example-2`.
- **Counting the stay-put move as a folder.** Ask which folder the user is in after it. Let them run `dot-trap`.
- **Subtracting all the up moves from all the names.** Ask whether every up move really climbed. Let them run `example-4`.

## Prerequisites

- Reading a list of strings in order.
- Keeping a running count in a loop.
