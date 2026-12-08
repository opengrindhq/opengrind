## Pattern

Many words checked against one set of requirements. Each word is reduced to counts, and counts are compared.

## Key insight

A word covers the whole second list exactly when it covers one combined requirement: for each letter, the largest count any second-list word needs. Merging the second list first turns many pair checks into one check per word.

## Questions that lead there

1. How many pairs is 10,000 words against 10,000 words?
2. If one second-list word needs two e's, what does a first-list word need to pass that word?
3. If a second-list word needs one e and another needs two, which one matters?
4. Can you pick one count per letter that every second-list word is satisfied by?
5. Once you have those counts, how many times do you need to read each first-list word?

## Traps

- **Checking only the letters.** Ask: "Does a word with one c pass a word that needs two c's?" Let them run `one-c-is-not-two`.
- **Adding the counts.** Ask: "If two second-list words both need a b, how many b's does the first word need?" Let them run `shared-letters-of-words2`.
- **Duplicates in the second list.** Ask: "Does repeating a word in the second list change what the first word must contain?" Let them run `duplicates-in-words2`.

## Prerequisites

- Counting with a fixed-size array or a map.
- Comparing two arrays position by position.
- Nested loops, and how their cost grows with the list lengths.
