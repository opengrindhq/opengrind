## Pattern

Backtracking: build a collection one word at a time, drop it once it breaks the limit, and undo each choice on the way back.

## Key insight

A larger collection needs every letter a smaller one inside it needed. So once a collection runs out of a letter, everything built on it can be dropped untried.

## Questions that lead there

1. Show `question`. Which two words can't be written together, and which letter decides it?
2. Each word is written or left out. How many collections do three words make? And 14 words?
3. How do you check one collection? Show `every-collection`, then step through it.
4. Look at the last row. Which two words had already made it impossible?
5. Could we just write the highest-scoring word that fits, again and again? Show `best-word-first`, then step through it.
6. A collection has run out of a letter. What happens if you add another word to it?
7. So build collections one word at a time. What do you need to keep to know whether the next word fits?
8. Show `take-or-skip`, then step through it. When `cab` fails after `add`, which boxes go, and why is `dee` still tried?
9. `cab` had already taken a `c` when it failed. What must happen to that `c` before the next try?
10. How does each collection get exactly one box?

## Traps

- **Writing the best word first.** Ask: "What does that word leave for the other two?" Let them run `greedy-trap`.
- **Counting each kind of letter once.** Ask how many copies a word with the same letter twice needs. Let them run `repeat-letters`.
- **Stopping at the first word that doesn't fit.** Ask whether a later word could still fit. Let them run `partial-letters`.
- **Keeping the letters of a word that failed partway.** Ask what the counts look like when the next word is tried. Let them run `example-1`.
- **Writing the same word again.** Ask where the next try should start in the list. Let them run `word-once`.

## Prerequisites

- Recursion, with a loop inside each call.
- Counting letters in a list of 26 numbers.
