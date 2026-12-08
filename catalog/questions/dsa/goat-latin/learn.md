## Pattern

A rewrite that works on each piece of text by its own rule, then puts the pieces back together.

## Key insight

Each word's new form depends only on the word itself and where it sits. So the whole job is one pass: decide the ending for each word, then join the words.

## Questions that lead there

1. Take one word. What single fact about it decides which rule applies?
2. Does that fact depend on the letter's case? Check what the rule says about capital vowels.
3. When a consonant moves to the end, what happens to its case?
4. How many extra a's does the third word get? How do you know without counting the words before it?
5. What must the joined result avoid at its edges?

## Traps

- **Capital vowels.** Ask: "Does the rule say only lower case counts?" Let them run `capital-vowel-trap`.
- **The moved letter keeps its case.** Ask what the capital G of Goat becomes. Let them run `capital-consonant-trap`.
- **One-letter words.** Ask what a one-letter consonant leaves behind when its first letter moves. Let them run `one-letter-consonant`.

## Prerequisites

- Strings: reading characters, slicing, and joining.
- Counting from a starting position in a loop.
