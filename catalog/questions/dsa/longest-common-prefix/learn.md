## Pattern

Vertical scanning: write the words one under another, and compare them one column at a time until a column fails.

## Key insight

A shared start has no gaps. So the first column where some word differs, or has already ended, rules out every longer answer. The search can stop there.

## Questions that lead there

1. Show `question`. How many letters from the left are the same in all four words?
2. The answer has to be the start of the first word. So what is the longest it could possibly be?
3. If the next word doesn't start with that, what would you do to it? Show `shrink`, then step through it.
4. After a cut, do you need to go back and check the earlier words again? Why not?
5. After each cut, where does the check start again from? What work does that repeat?
6. Now read down the words and not along them. What must be true of column 0 for its letter to be in the answer?
7. One column fails. Could a column further right still help? Show `columns`, then step through it.
8. What are the two ways a column can fail? Show `short-word`, then step through it.
9. What if no column ever fails?

## Traps

- **Only two words.** Ask: "Does the third word have a say?" Let them run `third-word-shorter`.
- **Only the first letter.** Ask: "Do all the words agree on the second letter too?" Let them run `prefix-is-word`.
- **Reading past the end.** Ask: "What letter does a word have after it has ended?" Let them run `one-letter-run`.
- **Empty words.** Ask: "What does an empty word share with anything?" Let them run `empty-among`, then `empty-first`, where the empty word leads the list.

## Prerequisites

- Strings, and reading one letter by its position.
- A loop inside a loop, and returning from the middle of both.
