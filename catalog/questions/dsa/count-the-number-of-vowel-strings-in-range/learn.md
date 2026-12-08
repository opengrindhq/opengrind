## Pattern

One pass over a range of positions, testing a short condition on each item.

## Key insight

Only the two outside letters of a word matter. The middle letters never change the answer, so every word costs the same small amount of work, however long it is.

## Questions that lead there

1. What makes one word a vowel string? Does the whole word matter, or only some of its letters?
2. Which positions in a word hold the letters that matter?
3. Which words do you have to look at, and in what order?
4. What happens to a one-letter word? Which letter do you check?
5. How much work is one word, and how many words are there?

## Traps

- **Checking only the start.** Ask: "Does the word also need to end on a vowel?" Let them run `starts-only-trap`.
- **Checking only the end.** Ask: "What about the first letter?" Let them run `ends-only-trap`.
- **Stopping one word short.** Ask: "Is the last word of the range inside the range?" Let them run `last-word-trap`.
- **One-letter words.** Ask: "How many letters does this word have, and which ones do you test?" Let them run `one-vowel-letter`.

## Prerequisites

- Reading a character from a string by its position.
- Inclusive ranges of positions, where both ends count.
