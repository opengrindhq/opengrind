## Pattern

Frequency counting: count what you have, count what each item needs, and compare the two.

## Key insight

Which copy of a letter a word takes doesn't matter, only how many copies there are. So a word can be spelled exactly when it needs no letter more often than chars has it. The counts of chars are made once and serve every word.

## Questions that lead there

1. Show `question`. How would you check just the first word by hand?
2. When a word has used a letter, what has to happen to that letter? And when the next word starts?
3. Show `pool`, then step through it. Why does the last n of the second word fail, when chars has an n?
4. In that picture, how much of the pool can one letter make you search? Does it matter which copy you find?
5. So what is all you need to know about the letters of chars? Show `tally`, then step through it.
6. How often do you have to make those counts, for a thousand words?
7. Now count one word's letters too. What do you compare, and what makes the word fail?
8. Show `compare`, then step through it. Why do leftover letters do no harm? Why does no word change the top row?
9. Would it be enough to ask whether each letter appears in chars? Show `only-appears`, then step through it. What did the check forget?
10. How many different letters can there be? What does that mean for the space you need?

## Traps

- **Checking only that a letter appears.** Ask: "How many l's does hello need, and how many does chars have?" Let them run `repeat-letter-trap`.
- **Needing every letter to be used.** Ask: "Does the word have to use every letter in chars?" Let them run `extra-letters-trap`.
- **Using up letters for good.** Taking a word's letters off the counts of chars leaves too few for the next word. Ask: "What does the second word start with?" Let them run `letters-reset-per-word`.

## Prerequisites

- Lists and strings, read one letter at a time.
- A map or a list used as a count for each letter.
