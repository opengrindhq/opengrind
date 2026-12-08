## Pattern

Collect the items in a lookup structure, then remove the ones that are covered by another item.

## Key insight

A word that is the ending of another word costs nothing extra, because the longer word already contains its letters in the right place. So only the words that are not endings of any other word add to the cost. Putting the words in a set and removing their endings finds exactly those.

## Questions that lead there

1. What does one word cost in the final string?
2. Where in a longer word can a shorter word be read from?
3. Does a word that appears twice need two spots?
4. If word A is the ending of word B, does A need a spot of its own?
5. How would you find out quickly whether a word is some other word's ending?

## Traps

- **Counting every word.** Ask: "What happens when the same word appears four times?" Let them run `all-same`.
- **Checking only the words before it.** Ask: "Does the order of the list change what is in the string?" Let them run `order-trap`.
- **Checking the beginning instead of the ending.** Ask: "Which end of the word cat does the word at match?" Let them run `prefix-not-suffix`.

## Prerequisites

- Sets and hash lookups.
- String slicing: reading the characters from a given position to the end.
- Reasoning about overlaps: when one thing sits inside another.
