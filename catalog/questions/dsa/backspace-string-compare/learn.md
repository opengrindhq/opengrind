## Pattern

Two pointers, one in each string, both walking from the right end and skipping the letters a backspace erases.

## Key insight

A # only erases letters to its left. Read from the right, and every # is met before its letter. A count of # still owed a letter says whether the next letter is erased or kept, so no text has to be stored.

## Questions that lead there

1. Show `question`. What text does each string leave?
2. How would you do it exactly as the editor does? Show `type-out`, then step through it.
3. Two # stand side by side. Which letters do they delete, and in what order?
4. What did we have to store to compare the two texts?
5. Reading from the left, when do you learn that a letter is gone?
6. On which side of a # are the letters it can erase? So what if you read from the other end?
7. You have passed two # and no letter yet. What must you remember when the next letter comes?
8. When can you be sure that a letter is kept? Show `from-the-end`, then step through it.
9. You have the next kept letter of each string. What do you check, and what comes after it?
10. What if the two letters differ?
11. What if one string runs out and the other still has a kept letter? Show `one-runs-out`, then step through it.

## Traps

- **Several backspaces in a row.** Ask: "How many letters do two # in a row delete?" Let them run `stacked-backspaces`.
- **Removing only the # marks.** Ask: "What happens to the letter before a #?" Let them run `letters-erased-trap`.
- **A # in an empty editor.** Ask: "What is there to delete?" Let them run `backspace-on-empty`.
- **One string runs out first.** Ask: "What letter is left with no match?" Let them run `one-runs-out`.

## Prerequisites

- Reading a string by position, in either direction.
- Keeping a count during a loop.
