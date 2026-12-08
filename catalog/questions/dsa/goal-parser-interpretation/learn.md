## Pattern

Decode a string made of tokens of different lengths, where the first character of each token tells you which one it is.

## Key insight

Each piece announces its own length. A G stands alone, a bracket followed by ) is an empty pair, and a bracket followed by a is the four-character al piece. Walk the command once and let the next character decide.

## Questions that lead there

1. How many characters does each kind of piece use?
2. When you see an opening bracket, which character should you look at next?
3. What does an empty pair decode to, and what does the al piece decode to?
4. If you always moved two characters at a time, where would you land after an al piece?
5. Do the two bracket pieces ever look alike at their first two characters?

## Traps

- **Stepping by two for every bracket.** Ask: "How long is the al piece? Does two characters cover it?" Let them run `lone-al`.
- **Removing the brackets.** Ask what an empty pair is supposed to become. Let them run `parens-trap`.
- **Decoding only the empty pairs.** Ask what the decoder maps the al piece to. Let them run `missed-al-trap`.

## Prerequisites

- Indexing a string by position and moving forward by a variable amount.
- Building a result by appending pieces in order.
