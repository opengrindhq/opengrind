## Pattern

Read a text one word at a time, change each word by its own rule, then join the words again.

## Key insight

A word's length settles the case of all its letters. So measure each word once, and fix it without looking at any other word.

## Questions that lead there

1. Show `question`. Which words start with a capital in the title to return, and which don't?
2. Count the letters in "or" and in "NOT". Where is the cut-off between short and long?
3. You read the first letter of a word. Can you write it down yet, or do you need to know something else?
4. For a long word, what happens to the first letter, and what happens to the rest? Show `one-long-word`, then step through it.
5. To fix "BE", what do you need to know about "to" and "or"?
6. So what would you do with one word, and then with the whole title? Show `fix-words`, then step through it.
7. How often is each letter read? What would it cost to measure the word again for every letter?

## Traps

- **Calling only one-letter words short.** Ask: "How many letters does 'IT' have, and which rule covers it?" Let them run `two-letter-trap`, then show the picture with the same title as this trap.
- **Giving every word a capital.** Ask: "What does the rule say about a word of a single letter, even when it comes first?" Let them run `single-letter-trap`.
- **Changing only the first letter of a long word.** Ask what "PARIS" should become. Let them run `one-word-caps`.

## Prerequisites

- Strings: reading a letter, taking the part after it, and changing its case.
- Cutting a text at its spaces, and joining the pieces again.
