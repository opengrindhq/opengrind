## Pattern

String matching with a prefix table (the prefix function of KMP), built once for each word. The string is then read once for each word.

## Key insight

The letters just matched are the start of the word. Their last few may begin it again. Keep the longest such run, short of all of them, after a mismatch and after a full match. So no letter of the string is visited twice for one word.

## Questions that lead there

1. Show `question`. Where does each word start? What do we return for the word that never appears?
2. How would you find every start of one word with no cleverness at all? Show `every-start`, then step through it.
3. Stop at start 3, the first match. Which start should we try next, and why not start 8?
4. Show `jump-past`, then step through it. Which start was lost?
5. Back in `every-start`, start 1 matched three letters and failed. What do we already know about those letters of the string?
6. Which of those three letters could begin a new match? Did you need the string to answer?
7. So what could we work out from the word before reading the string? Show `fallback`, then step through it.
8. Show `slide`, then step through it. Stop at the first mismatch after a few letters agreed. How many letters are kept, and where does the word move?
9. Why is it safe to skip the row between?
10. Stop at the first full match. What should happen next, if another match may begin inside this one?
11. How many times is each letter of the string visited? What does that make the cost for one word, and for all of them?

## Traps

- **Jumping past a match.** Ask: "After a match at 0, what is the first place the next one could start?" Let them run `overlap-run`.
- **Starting from nothing after a full match.** Ask which letters of the match could begin the next one. Let them run `long-run`.
- **Starting from nothing after a mismatch.** Ask what the last letters matched have in common with the word's start. Let them run `example-4`.
- **Stopping one start early.** Ask for the last start that leaves room for the word. Let them run `word-at-end`.
- **Trying starts where the word doesn't fit.** Ask what happens when the word is longer than the string. Let them run `longer-word`.

## Prerequisites

- Comparing two strings letter by letter.
- Reading a value from an array that the same loop is filling.
- Counting work across a whole loop, not only one pass.
