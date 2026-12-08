## Pattern

Turn a substring into the difference of two running values. Then count pairs of earlier values whose difference is allowed.

## Key insight

The odd letters of a substring are what is left when you take the running flags at its end and remove the running flags before its start. Each letter's flag is a single bit, so "at most one odd letter" means the difference has at most one bit set. Only a few earlier values can match, so counting them is quick.

## Questions that lead there

1. How many substrings does checking every pair of positions cover for 100,000 letters?
2. Which letters are odd in a substring? Can you track that as you move along the word?
3. If you know the flags at the start and at the end, how do you get the flags of the part between them?
4. What does a wonderful substring's difference look like in bits?
5. Which earlier positions can pair with the current one?
6. How many earlier positions does that take to check, with ten letters?

## Traps

- **Missing the tenth letter.** Ask how many letters the flip loop covers, and whether the letter j gets its own flip. Let them run `jaj-trap`.

## Prerequisites

- Bit operations: XOR, setting and clearing a bit, and testing whether a number is a power of two.
- Counting pairs with a table of earlier values.
