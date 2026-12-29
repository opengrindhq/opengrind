## Pattern

Counting equal pairs with a hash map: give each item a key that says what makes two items match, then count the earlier items with the same key.

## Key insight

Two words are similar exactly when they use the same letters. So one lookup of a word's letters finds how many earlier words it pairs with.

## Questions that lead there

1. Show `question`. Which two words are similar, and what did you ignore to see it?
2. How could you write a word so that repeats and order are gone?
3. How would you count the pairs with no cleverness at all? Show `every-pair`, then step through it.
4. How many comparisons is that for 100 words?
5. In that picture, what does the last word really need to know about the earlier ones?
6. What could you keep as you go, so that one look answers it?
7. If two earlier words use the same letters as this one, how many new pairs does it make?
8. Show `lookup`, then step through it. What does one lookup settle in the triangle?
9. Why look up first, and count the word only afterwards?

## Traps

- **Keeping the repeats in the key.** Ask: "Do aa and a use the same letters?" Let them run `same-letters-diff-length`.
- **Adding 1 for each word that finds a match.** Ask how many pairs the last word of a group of three makes. Let them run `example-2`.
- **Counting the word before looking it up.** Ask what a list with a single word should give. Let them run `one-word`.
- **Accepting a word whose letters are only part of the other's.** Let them run `different-letters`.

## Prerequisites

- Loops over a list of strings.
- Hash maps: reading a value with a default, and updating it.
- Sets, or bits in an integer, for holding each letter once.
