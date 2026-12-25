## Pattern

A linear scan: read the list from the front and stop at the first match.

## Key insight

The list can be in any order, so a miss rules out one position and nothing else. Reading from the front makes the first match we meet the first in the list. The answer -1 is only known after the last position has missed.

## Questions that lead there

1. Show `question`. What do we return here, the number or its position?
2. Before reading any number, which answers are possible? Don't forget the one for "not in the list".
3. We read one number and it isn't the target. Which answers does that rule out?
4. Does that miss tell us anything about the numbers we haven't read?
5. The target may appear twice, and we want the first one. Which end should we start from?
6. We reach a match. Is there any reason to read on? Show `first-match`, then step through it.
7. Now the target isn't in the list. After one miss, can we return -1 yet?
8. When can we? Show `no-match`, then step through it.
9. How many numbers do we read in the worst case, and could any method skip one?

## Traps

- **Returning the last match.** The code saves each match and carries on. Ask which match the question wants. Let them run `repeat-trap`.
- **Returning the length when nothing matches.** Ask what the question says to return for a missing target. Let them run `missing-trap`.
- **Returning -1 at the first miss.** The return sits inside the loop. Ask what is known about the numbers not read yet. Let them run `increasing`.
- **Reading the first number before the loop.** Ask what happens when there is no first number. Let them run `empty-list`.

## Prerequisites

- Lists and positions counted from 0.
- A loop that can return before it ends.
