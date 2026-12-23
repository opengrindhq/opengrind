## Pattern

Two pointers that mark the start and end of one run at a time, then jump to the next run.

## Key insight

A run ends at the first different character, and the next run starts at that same place. So one pass finds every run, and its length is `end - start`.

## Questions that lead there

1. Show `question`. Which characters of the list became the `4` in the new list?
2. If two equal characters have another one between them, are they one run?
3. Where does the first run end, and how do you know? Show `scan`, then step through it.
4. The character that ended a run: which run does it belong to?
5. The last run has no different character after it. What stops `end` there?
6. `start` and `end` are known. How long is the run?
7. What do you write for a run of one? Look at the `y` in `scan`.
8. What does a count of ten need that a count of nine doesn't? Show `symbol-count`, then step through it.
9. There are two loops, one inside the other. How many times does `end` pass each character?

## Traps

- **Counting a lone character.** Ask: "What should a run of one look like in the new list?" Let them run `lone-then-run`.
- **A count of ten as one character.** Ask: "How many characters does the number ten take?" Let them run `ten-equal`.
- **Losing the last run.** Code that writes a run only when it meets a different character never writes the last one. Let them run `run-at-end`.
- **Counting each character over the whole list.** Equal characters that are apart are separate runs. Let them run `alternating`.

## Prerequisites

- Reading a list from left to right with an index.
- Turning a number into text to get its digits.
