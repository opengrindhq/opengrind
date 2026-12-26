## Pattern

Substring search: looking for a short word inside a longer text by comparing it at each start, one word at a time.

## Key insight

A word is in the text exactly when all its letters agree at some start. Each word can be checked on its own, because one word's answer never affects another's.

## Questions that lead there

1. Show `question`. Which of these words can you find in the text by eye? How did you do it?
2. Does the answer for one word tell you anything about the next word?
3. Pick one place in the text. What has to agree before you can say the word begins there?
4. When can you answer true? When are you sure enough to answer false? Show `each-word`, then step through it.
5. A word has 4 letters and the text has 10. What is the last start where it fits?
6. What if the word is longer than the text? Show `no-room`, then step through it.
7. Could you compare lower-case copies instead? Show `lower-case`, then step through it.
8. Could you cut the text at its spaces and look for an equal piece? Show `pieces-only`, then step through it.
9. How many letters do you compare at most, for 1,000 words of 10 letters and a text of 1,000 characters?

## Traps

- **Ignoring case.** Ask whether a capital letter and its small form are the same character here. Let them run `case-only`.
- **Matching whole pieces only.** Ask whether a word can sit inside a longer word. Let them run `inside-token`.
- **Stopping one start early.** Ask where the word begins when its last letter is the last letter of the text. Let them run `example-1`, then `full-length-word`.

## Prerequisites

- Strings, positions counted from 0, and copying out part of a string.
- A loop inside a loop.
