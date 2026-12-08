## Pattern

Count items in one pass with a table, then pick the item with the largest count.

## Key insight

Clean each word first, so that words that look different are counted as one. Then a single table of counts answers the question.

## Questions that lead there

1. What separates one word from the next?
2. Which spellings should count as the same word?
3. Should the cleaning happen before or after the banned check?
4. Once every word is counted, how do you find the largest count?
5. How long does one pass over the paragraph take?

## Traps

- **Keeping capital letters.** Ask: "Are Ball and ball the same word in this paragraph?" Let them run `case-split-trap`.
- **Keeping punctuation on a word.** Ask: "What is the word in ball, ball, hat.?" Let them run `punctuation-trap`.
- **Treating an apostrophe as part of a word.** Ask: "Is it's one word or two here?" Let them run `apostrophe-split`.
- **Checking the banned list before lowercasing.** Ask: "Would HIT be banned?" Let them run `banned-upper`.

## Prerequisites

- Hash tables for counting.
- Splitting text into words, and reading a string one character at a time.
