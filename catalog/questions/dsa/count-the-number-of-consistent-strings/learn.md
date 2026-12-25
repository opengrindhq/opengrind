## Pattern

Write down the allowed letters once, as flags in one number. Then test each word against that number.

## Key insight

A word is good when none of its letters falls outside the allowed ones. With one flag for each letter, a single operation finds every letter that is in the word and not in `allowed`. If that leaves nothing, the word is good.

## Questions that lead there

1. Show `question`. Which of these words are good, and which letter rules one out?
2. In `xa`, the `x` is allowed. Why doesn't that settle it?
3. How would you check one word by hand? Show `each-letter`, then step through it.
4. When can we stop reading a word? When can we count it?
5. How many times did that run search `allowed`? Did `allowed` ever change?
6. What do we need to know about `allowed` so that no search is needed? How many letters are there at most?
7. If every letter has its own flag, what does the row for a word look like? Show `letter-flags`, then step through it.
8. What does the second `c` of `cc` change? Does the rule care how many times a letter appears?
9. Put the word's row under the allowed row. What does a letter that breaks the rule look like?
10. Which operation keeps only those flags? Show `outside-flags`, then step through it.
11. A good word may leave out an allowed letter. Does that put a 1 in the outside row?
12. What did we save, and what do we still have to read?

## Traps

- **Checking only the first letter.** Ask: "Does the first letter decide the whole word?" Let them run `first-letter-trap`.
- **Counting a word that shares one letter with the allowed ones.** Ask: "What about its other letters?" Let them run `any-not-all`.
- **Asking for the word's row to equal the allowed row.** Ask: "Must a good word use every allowed letter?" Let them run `example-1`.
- **Keeping the previous word's flags.** Ask: "What should the row look like when a new word starts?" Let them run `example-1`.

## Prerequisites

- A loop inside a loop: every word, then every letter of it.
- Binary numbers, and what AND, OR, NOT and a left shift do to bits.
