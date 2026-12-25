## Pattern

Label each item with its group once, then check that all the labels in a word agree.

## Key insight

Give every letter the number of its row. A word stays on one row exactly when all its row numbers are equal, so one lookup for each letter answers the question.

## Questions that lead there

1. Show `question`. Pick one of the words. How do you tell, by hand, whether it stays on one row?
2. How would code find the row of a single letter, with no cleverness at all?
3. The same letter turns up again in the next word. Does its row ever change? What could we write down?
4. Show `number-keys`, then step through it. What does a letter's number tell us, and how many letters are there to number?
5. Write a word as its row numbers. What must be true of the numbers if the word stays on one row?
6. Show `one-number`, then step through it. Before the step for `onto`, ask what its numbers will be and whether it stays.
7. The last word there is all capitals. What has to happen before its letters are looked up? Which form of the word goes in the answer?
8. Could we read fewer letters, say the first and the last? Show `only-the-ends`, then step through it.
9. How many lookups is that for all the words together, and how much is stored?

## Traps

- **Forgetting capitals.** Ask whether a capital letter and its small letter are on different keys. Let them run `top-row-words`.
- **Returning the lower-case copy.** Ask what the caller expects to get back. Let them run `letters-both-cases`.
- **Checking only the ends.** Ask what a letter in the middle could be doing. Let them run `first-last-trap`.

## Prerequisites

- Strings and looping over their letters.
- Lookup tables, such as a dictionary or an array indexed by letter.
- Converting letters to lower case.
