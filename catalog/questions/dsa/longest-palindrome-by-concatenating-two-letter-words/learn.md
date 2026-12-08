## Pattern

Count the items, then match each one with its partner. Whatever is left over decides the middle.

## Key insight

A palindrome built from two-letter words is a stack of mirrored pairs, with at most one word in the middle. A word that is not a palindrome can only be placed at one end if its reverse is placed at the other, so it pairs with its reverse. A palindrome word pairs with another copy of itself. Each pair adds four letters. One leftover palindrome word can go in the middle for two more.

## Questions that lead there

1. If the first word of the palindrome is "ab", what must the last word be?
2. Does a word that reads the same backwards need a partner, or can it stand alone?
3. If you have three copies of one word, how many can be paired, and what is left over?
4. How do you count how many copies of each word you have, without checking the list again and again?
5. Where can one unpaired word go, and how many letters does it add?
6. Which words in the list never get a partner, and what does that mean for the answer?

## Traps

- **Forgetting the middle word.** Ask: "What happens to a palindrome word with no partner left?" Let them run `center-trap`.
- **Adding the middle word too often.** Ask: "Does the middle need a word when every palindrome word is paired?" Let them run `center-always-trap`. Ask too: "How many words fit in the middle?" Let them run `many-leftovers`.
- **Pairing only identical words.** Ask: "Can "lm" and "ml" sit at the two ends of one palindrome?" Let them run `mirror-trap`.

## Prerequisites

- Counting items with a map.
- Reversing a short string.
- Reasoning about pairs and a single leftover.
