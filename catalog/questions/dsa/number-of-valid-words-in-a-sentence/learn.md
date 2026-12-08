## Pattern

Break the input into tokens, then check each token against a short list of rules, one scan per token.

## Key insight

The rules are about where a character sits: hyphens need letters on both sides, and a mark must be the last character. A single pass that tracks the position and the counts checks every rule, and it can stop at the first failure.

## Questions that lead there

1. Which rules are about one character, and which are about its neighbours?
2. Where in a token may a hyphen sit? Where may a punctuation mark sit?
3. What happens to a token that is only one punctuation mark?
4. How many hyphens and marks may one token have?
5. What do the repeated spaces in the sentence do to your split?

## Traps

- **A mark in the middle.** Ask: "Where must the mark be?" Let them run `mark-in-middle`.
- **A hyphen at the edge.** Ask: "What has to be on each side of the hyphen?" Let them run `hyphen-at-end`.
- **A lone mark.** Ask: "Does a valid word need a letter?" Let them run `lone-mark`.

## Prerequisites

- Splitting a string into pieces on a separator.
- Looping over the characters of a string, with indices.
