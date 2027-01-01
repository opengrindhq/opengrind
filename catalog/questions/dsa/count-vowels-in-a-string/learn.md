## Pattern

A single pass over a string, where each item gets a yes or no of its own and a count adds up the yeses.

## Key insight

Whether a character is a vowel depends on that character alone. So one look at each is enough: if it is one of the ten vowel letters, add one to the count.

## Questions that lead there

1. Show `question`. Which characters count here, and which don't?
2. Suppose you could only look for one letter at a time. How would you get the total?
3. Show `column-by-column`, then step through it. How many times is the string read?
4. Why can't adding up the ten walks count a character twice?
5. To decide about the l, do you need to know anything about the other characters?
6. So what could you ask each character, the one time you read it?
7. Show `row-by-row`, then step through it. What does one step settle that took ten walks before?
8. What is the only thing you carry from one character to the next?
9. Show `small-letters-only`, then step through it. Why does the capital A find no match?

## Traps

- **Listing only the small vowels.** Ask: "Is a capital A the same character as a small a?" Let them run `upper-vowels-trap`.
- **Counting y.** Ask what the statement says about it. Let them run `y-is-not-a-vowel`.
- **Counting which vowels appear, not how many.** Ask: "What happens to the second i in Mississippi?" Let them run `repeats`.

## Prerequisites

- Walking a string character by character.
- Checking whether a character is in a short string.
