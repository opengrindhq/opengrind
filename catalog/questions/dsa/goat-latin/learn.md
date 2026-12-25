## Pattern

Change each word by its own rule in one pass, then join the pieces back together.

## Key insight

A word's new form depends only on its first letter and its place. So each word can be finished before the next one is read.

## Questions that lead there

1. Show `question`. Compare each word with the one under it. What was added to every word?
2. Two of the words also had a letter move. What do their first letters have in common?
3. To change `night`, what do you need to know about the other three words? Is its place enough?
4. So what would you do with one word, step by step? Show `change-word`, then step through it.
5. `Owls` starts with a capital. Which rule does it follow, and why?
6. What happens to the case of a letter that moves?
7. How do you know a word's place when the same word comes twice?
8. How many extra a's do four words need in all? And w words? Show `count-the-as`, then step through it.

## Traps

- **Missing the capital vowels.** Ask: "Does the rule say that only lower case counts?" Let them run `capital-vowel-trap`.
- **Lowering the letter that moves.** Ask what the capital G of Goat becomes. Let them run `capital-consonant-trap`.
- **Counting places from 0.** Ask how many extra a's the first word gets. Let them run `one-letter-vowel`.
- **Finding a word's place by looking it up in the list.** Ask which position a lookup gives for the second of two equal words. Let them run `repeated-words`.

## Prerequisites

- Strings: reading a character, taking the part after it, and joining.
- Counting positions in a loop, starting from 1.
