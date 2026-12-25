## Pattern

Settle one of two conditions with a sort, then sweep once with a running maximum for the other.

## Key insight

Walk from the highest attack down. Everyone with more attack has already been passed, so one number, the best defense passed, says whether the current character is beaten. Equal attacks need care: the lower defense must be met first, so that a tie never looks like a win.

## Questions that lead there

1. Show `question`. What does it take for one character to beat another? What about a tie?
2. How would you find the weak characters with no cleverness at all? Show `every-pair`, then step through it.
3. Which characters cost a full pass over the list? How many comparisons could that be for 100,000 characters?
4. In what order could you take the characters, so that everyone with more attack has already been passed?
5. Then only defense is left to compare. Which one of the characters passed is enough to look at?
6. Two characters have the same attack. Does it matter which one you meet first? Show `equal-attack`, then step through it.
7. How should the sort order equal attacks, if you walk from the end?
8. Now put it together. Show `sweep`, then step through it. Before each step, ask whether the next dot is strictly inside the blue.
9. If the best defense passed is above the current one, how do we know its owner also has more attack?

## Traps

- **Treating a tie in attack as a win.** Sorting equal attacks with the lower defense first makes the walk from the end meet the higher one first. Ask whether the two can beat each other. Let them run `equal-attack-pair`.
- **Treating a tie in defense as a win.** Comparing with "at most" in place of "below" counts equal defenses. Let them run `equal-defense-pair`.
- **Comparing with every character.** The answers are right, but it is too slow when nobody is weak. Ask how many comparisons that takes, then let them time it on `max-staircase`.

## Prerequisites

- Sorting a list of pairs by one value, with the other value to break ties.
- Keeping a running maximum while walking a list.
- The difference between "below" and "at most".
