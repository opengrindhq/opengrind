## Pattern

Read a text one piece at a time, and fix each piece by its own rule.

## Key insight

The case of a word depends only on that word's length. A word never needs to know about its neighbours.

## Questions that lead there

1. Which letters of a word does the rule change, and which does it leave alone?
2. Does the rule for one word ever depend on another word?
3. Where is the line between the two cases? Count the letters in "of" and in "that".
4. How would you build the answer for one word, and then for the whole title?

## Traps

- **Two-letter words.** Ask: "How many letters does 'IT' have, and what should happen to it?" Let them run `two-letter-trap`.
- **One-letter words.** Ask: "What does the rule say about a word made of a single letter?" Let them run `single-letter-trap`.

## Prerequisites

- Strings: reading characters, changing their case, and splitting on a separator.
- Building a result from parts and joining them back together.
