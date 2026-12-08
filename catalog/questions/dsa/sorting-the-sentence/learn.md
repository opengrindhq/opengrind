## Pattern

Each item carries its own place as a number. Use that number to put the item where it belongs, then clean the item up.

## Key insight

The digits are the positions from 1 to n, and each one is used once. So every word has exactly one right place, and you can put it there without comparing it to any other word.

## Questions that lead there

1. Which part of each word tells you where it goes?
2. Are the digits unique? What does that say about how many places there are?
3. If every word has its own place, how many places do you need?
4. What do you do with a word once you know its place?
5. Could you also get the order right by sorting the words? What would the sort use as its key?

## Traps

- **Sorting the whole word.** Ask: "Which part of the word decides its place?" Let them run `alphabet-trap`.
- **Mixed case.** Ask how a plain text sort orders an uppercase letter against a lowercase one. Let them run `upper-first-trap`.
- **Leaving the digit in.** Ask what the output should look like. Let them run `typical-three`.

## Prerequisites

- Splitting a string on spaces.
- Either sorting a list by a key, or using a list as a set of numbered places.
