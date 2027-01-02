## Pattern

Backtracking over orderings: grow one string a character at a time, record it, then undo the last choice and try the next.

## Key insight

A string that uses a character twice can't be mended by adding more. So only ever add a character that is still free. Record the string at three characters, and keep growing it, because longer strings count too.

## Questions that lead there

1. Show `question`. Which lengths are allowed here, and why are there only six strings?
2. How could you be sure to miss nothing, with no cleverness at all? Show `try-all`, then step through it.
3. Look at the grid of two letters. Can a string that starts with the same letter twice ever count?
4. So when should we stop working on it? Show `skip-used`, then step through its first step.
5. We have recorded the first string. What must we take back to reach the second? Step to check.
6. What would go wrong if we took the letter off the string but still called it used?
7. Now there are four letters. We have just recorded a string of three. Are we done with it? Show `keep-going`, strings of three first, then strings of four.
8. How many strings start with each letter there, and how many is that in all?
9. What happens when the list has only two characters?

## Traps

- **Going back at length three.** Ask: "With four letters, can a string have four?" Let them run `four-letters`: only 24 of the 48 strings come back.
- **Leaving a character marked as used.** Ask what is free after the first string is recorded and taken apart. Let them run `three-reversed`: only one string comes back.
- **Only adding characters from further right.** Ask whether a string can start with the last letter. Let them run `three-reversed`: five of the six strings are missing.
- **Saving the shared list itself, not a copy.** In Python, the shared list ends up empty, so every saved entry would too. Ask what it holds when the search ends. Let them run `three-reversed`.

## Prerequisites

- Recursion: a function that calls itself and then carries on where it was.
- A list of flags that says which items are in use.
