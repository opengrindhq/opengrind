## Pattern

Use a hash set or boolean array to detect the first repeated element during a linear scan.

## Key insight

The first letter to appear twice is the character whose second occurrence has the smallest index. By scanning from left to right and remembering visited letters, the first time we encounter a character already seen gives the answer immediately without scanning the rest of the string.

## Questions that lead there

1. What defines whether a character has appeared twice?
2. If you scan from left to right, what is the meaning of the first duplicate you hit?
3. Do you need to know how many times a character appears across the entire string?
4. How quickly can you check whether the current character was seen earlier?

## Traps

- **Counting frequencies first.** Returning the first letter in the string that eventually has frequency 2 fails when another letter repeats earlier; test with `early-repeat-trap`.
- **Selecting the most frequent letter.** A letter appearing twice early can be beaten in count by a letter appearing three times later; test with `triple-repeat-trap`.

## Prerequisites

- String iteration.
- Basic set operations or fixed-size array indexing.
