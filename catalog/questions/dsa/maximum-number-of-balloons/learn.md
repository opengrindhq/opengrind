## Pattern

Count how many of each item you have, then ask how many complete sets those counts can make. The scarcest item sets the limit.

## Key insight

The order of the letters doesn't matter. Only how many of each letter there are. One copy of the word needs one of most letters and two of l and o. So each letter gives a limit: its count, or its count divided by how many one copy needs. The answer is the smallest of those limits.

## Questions that lead there

1. Does the order of the letters in the text change the answer? Try two strings with the same letters in different orders.
2. How many of each letter does one copy of the word need?
3. Which letter limits the count when the text has plenty of everything except one?
4. What does a letter that is needed twice do to the limit?
5. Can you find the answer in one pass and a few steps, without building copies?

## Traps

- **One of each.** Ask: "How many l's does one copy need?" Let them run `one-letter-short`.
- **Halving everything.** Ask which letters appear twice in the word. Let them run `exact-word`.
- **Rounding an odd count up.** Ask how many pairs three o's make. Let them run `two-words-mixed`.
- **Missing letter.** Ask what happens when one of the letters is absent entirely. Let them run `missing-n`.

## Prerequisites

- Counting with a map or a fixed-size array.
- Integer division, and taking a minimum.
