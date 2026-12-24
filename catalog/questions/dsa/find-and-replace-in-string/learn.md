## Pattern

Check every edit against a string that never changes, then sort the ones that match and write the result in one walk from left to right.

## Key insight

Positions stay true only while the string stays the same. So decide which edits count before replacing anything, then build a new string from copied text and targets.

## Questions that lead there

1. Show `question`. Which of these three edits really change something?
2. Say we apply the edits one after another. Show `in-turn`, then step through it. What did the second edit look for, and what did it find?
3. Where did the letters it wanted go? Why did they move?
4. Which string do the positions in the edits belong to?
5. What could you do first, before changing any text? Show `check`, then step through it.
6. The second source starts with the right letter. Why is that edit dropped?
7. You now know which edits count. In what order would you like them, to write the answer from left to right?
8. What goes into the answer between two kept edits?
9. Show `join`, then step through it. After a target is written, where in `s` do you go on from?
10. What is left to do after the last kept edit?

## Traps

- **Applying the edits in turn.** Ask: "The first edit made the text longer. Where is the second edit's source now?" Let them run `sequential-trap`.
- **Skipping the check.** Ask: "What should happen when the source is not at that position?" Let them run `unchecked-trap`.
- **Reading past the end.** Comparing letter by letter needs a bound. Ask: "The source is longer than what is left of the string. What does your loop read?" Let them run `source-past-end`.
- **Using the edits in the order given.** Ask: "The first edit in the list is near the end. What have you copied by then?" Let them run `out-of-order`.
- **Moving on by the target's length.** Ask: "Does your position count letters of the old string or of the new one?" Let them run `longer-target`.

## Prerequisites

- Comparing a short text with part of a string.
- Sorting items by a number.
- Building a string from a list of pieces.
