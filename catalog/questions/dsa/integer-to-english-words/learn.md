## Pattern

Cut a number into fixed-size pieces, handle each piece with the same small routine, then join the results with their scale words.

## Key insight

Up to 2^31 - 1 there are only three scale words: Thousand, Million and Billion. Every block of three digits is spelled the same way, and only a zero block is left out.

## Questions that lead there

1. How would you say 7 out loud? Then 21, then 105. Which words does each one need?
2. What changes in the words when the hundreds digit is zero?
3. Take 1000 and then 1000000. Which block gives Thousand, and which gives Million?
4. Could one routine spell any block, wherever it sits in the number?
5. What should a block that is all zeros add to the answer?

## Traps

- **Teen numbers.** Ask how you would say fifteen. Let them run `teen-trap`.
- **The word And.** Ask which words the rules allow after a hundred. Let them run `and-trap`.
- **Zero.** Ask what the number zero should say. Let them run `zero-only`.
- **Stray scale words.** Ask what a zero block in the middle should add. Let them run `one-million`.

## Prerequisites

- Integer division and remainders.
- Building a list of words and joining it with spaces.
