## Pattern

Frequency counting using a hash map or direct-access alphabet table.

## Key insight

Since we only care about characters that actually appear in the string, we count the occurrence of every character and verify that all non-zero counts are identical. Lowercase English characters allow using a fixed-size 26-element array for `O(1)` extra space.

## Questions that lead there

1. How do you find the frequency of each character in a string?
2. What should you do with characters from the alphabet that never appear in the string?
3. If all frequencies are identical, what is the size of the set of frequencies?
4. How does a single unique character behave?

## Traps

- **Divisibility shortcut:** A string length divisible by the number of unique characters does not imply equal frequencies, as in `divisible-length-trap`.
- **Assuming at least two distinct characters:** A string with only one character repeated satisfies the condition that all characters have equal counts, as caught in `all-same-character-trap`.

## Prerequisites

- Hash maps or character counting arrays.
- Iterating over map values or non-zero array elements.
