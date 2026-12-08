## Pattern

Count the letters in each word, then keep the smallest count per letter across all the words.

## Key insight

A letter can appear in the answer only as many times as the word with the fewest copies of it. So one running minimum per letter, taken across the words, is the whole answer.

## Questions that lead there

1. How many copies of one letter does each word have?
2. Which word limits how many copies of a letter can be in the answer?
3. If a letter appears twice in every word, how many times does it go in the answer?
4. What do you need to keep for each letter as you read the words one at a time?
5. Is there a way to store that without a list of every letter in every word?

## Traps

- **Keeping each letter once.** Ask: "What happens to a letter that appears twice in every word?" Let them run `repeated-letters-trap`.
- **Checking only the first and last word.** Ask: "Do the words in the middle count?" Let them run `middle-word-trap`.

## Prerequisites

- Strings and iterating over their letters.
- Counting with a table or a map.
- Sets and what they keep and drop.
