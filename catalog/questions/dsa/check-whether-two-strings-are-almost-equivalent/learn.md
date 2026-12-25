## Pattern

Compare two collections by how many of each item they hold, not by where each item sits.

## Key insight

The rule asks only about the gap between two numbers, never the numbers themselves. So one count for each letter is enough: word1 adds one, word2 takes one away, and what is left is the gap. The words are close when every count ends at most three away from zero.

## Questions that lead there

1. Show `question`. Pick the letter z. What do you need to know about it, and from which word?
2. Does it matter where in a word a letter sits?
3. If you did one letter at a time, how many times would you read each word?
4. Do you need both numbers for a letter, or only the gap between them? Could one number hold that gap while you read?
5. Show `tally`, then step through it. What does a count below zero say? Why does 3 away from zero still pass?
6. A count may pass 3 after word1 alone. Why can't you stop there and say false?
7. Which letters must be checked at the end? Show `word1-only`, then step through it. Which letter did nobody compare?
8. Show `other-letter`, then step through it on the same words. What did the count of e catch?
9. Show `strict`, then step through it. Which word in the rule does this check get wrong?

## Traps

- **Checking only the letters of word1.** Ask whether a letter that only word2 has can have a gap. Let them run `unseen-letters`.
- **Refusing a gap of exactly three.** Ask what "at most three" allows. Let them run `exact-limit`.
- **Forgetting that a count can be below zero.** Ask what a count of -4 says, and whether testing `count <= 3` refuses it. Let them run `unseen-letters`.
- **Comparing position by position.** Ask whether two words with the same letters in another order are close. Let them run `example-3`.

## Prerequisites

- Reading a string letter by letter.
- A list used as a count for each letter, found from the letter's place in the alphabet.
- Absolute value, the distance of a number from zero.
