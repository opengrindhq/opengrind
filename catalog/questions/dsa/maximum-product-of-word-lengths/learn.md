## Pattern

Check every pair, but make each check cheap by turning each word into a small number.

## Key insight

There are only 26 letters, so a word's letters fit in one number with one bit per letter. Two words share no letter exactly when their numbers have no bit in common.

## Questions that lead there

1. How many pairs are there for 1,000 words? Which pairs could you skip straight away?
2. What do you need to know about two words to decide whether they can pair?
3. Could you work out each word's letters once, instead of again for every pair?
4. How many different letters can one word use? What does that say about how big each record must be?
5. If every letter has its own slot, what does a single operation tell you about two words?

## Traps

- **Stopping at the first partner.** Ask: "Is the first word that fits always the best one?" Let them run `first-partner-trap`.
- **Using XOR for the letter test.** Ask what a zero XOR really means. Let them run `shared-letter-pair`.
- **Forgetting the zero answer.** Ask what to return when no pair qualifies. Let them run `two-words-shared`.

## Prerequisites

- Nested loops over pairs of items.
- Binary numbers, and the bitwise AND.
