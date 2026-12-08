## Pattern

Count the things that end at each position, then add them up as you go.

## Key insight

Every uniform substring has a last letter. The uniform substrings that end at a letter are the ones that end at the letter before, each stretched by one, plus the letter on its own, if the two letters match. So one number carried from letter to letter gives the whole count, and a long run never needs to be walked again.

## Questions that lead there

1. For one letter, how many uniform substrings end right there?
2. If the letter matches the one before it, what happens to the substrings that ended before?
3. In the string aa, which substrings end at the second a?
4. If you walk every start in a long run, how many times is each letter visited?
5. So how many numbers do you need to carry from one letter to the next?

## Traps

- **Counting a run by its length.** Ask: "How many uniform substrings does aa have?" Let them run `double-letter`.

## Prerequisites

- Walking a string one letter at a time with a loop.
- Modular arithmetic for keeping a total within a limit.
