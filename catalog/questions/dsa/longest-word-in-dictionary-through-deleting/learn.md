## Pattern

Two pointers moving the same way: one walks `s`, the other moves through the word only on a match. A simple rule then picks the best of the words that pass.

## Key insight

The letters of the word must be found in `s` in order, and taking the first match of each is always safe. A later match would only leave fewer letters for the rest. So one walk over `s` settles a word.

## Questions that lead there

1. Show `question`. Pick one word. How would you check by hand whether it can be made?
2. How many letters can a word and s share, in order? What must that number be for the word to be made? Show `tables`, then step through it.
3. How many cells is that for 1,000 words, each with 1,000 letters, and 1,000 letters in s?
4. We only need a yes or no. As you read s, which one letter of the word matters right now?
5. The letter you need appears twice in s. Which one do you take, and why? Show `walk`, then step through it.
6. In `walk`, why can't the second word be made, when all its letters are in s?
7. Two words can both be made and have the same length. Which do you keep?
8. Which words can you skip without reading s at all? Show `choose`, then step through it.
9. What do you return when no word can be made?

## Traps

- **Letters present, order ignored.** Ask whether you can read the word from s in order. Let them run `order-trap`.
- **First in the dictionary on a tie.** Ask which word the problem wants when two are equally long. Let them run `tie-alphabet`.
- **Reading past the end of the word.** Ask what letter is needed once the whole word is found. In Python and Java, a missing check stops with an error on `example-4`.

## Prerequisites

- Walking a string with one position and moving a second position on matches.
- Comparing strings alphabetically.
