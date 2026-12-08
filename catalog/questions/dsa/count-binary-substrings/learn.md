## Pattern

Group the digits into blocks first. The answer then depends only on neighbouring blocks, not on every substring.

## Key insight

A balanced substring with a boundary inside it uses the same count of digits from both sides of that boundary. The shorter neighbouring block is the limit, so each boundary is worth the shorter block's length.

## Questions that lead there

1. Which substrings meet the rule? What shape must they have?
2. How many substrings does the brute force try at the largest limit?
3. If you cut the string at every change of digit, what do the pieces look like?
4. Take a boundary between two pieces. How many digits can a balanced substring take from each side?
5. Which of the two pieces sets that number?

## Traps

- **Mixed digits.** Ask whether the rule allows the digits to be interleaved. Let them run `ungrouped-trap`.
- **Far-apart blocks.** Ask whether a substring can skip over a block in the middle. Let them run `every-run-pair-trap`.
- **The longer block.** Ask which side runs out first when pairing up digits. Let them run `larger-run-trap`.

## Prerequisites

- Scanning a string once and keeping a little state.
- Taking the minimum of two numbers.
