You are given a text and a threshold. Learn new tokens from the text itself, then return the token ids the text turns into.

Start with one token per character. The starting tokens are the distinct characters of the text in sorted order, so the smallest character gets id 0, the next gets id 1, and so on.

Then repeat these steps:
- Count every adjacent pair of tokens in the current list. Overlapping pairs count separately, so `aaa` holds two `aa` pairs.
- Pick the pair with the highest count. If several pairs tie, pick the one whose first occurrence is earliest in the current list.
- If that highest count is below the threshold, stop.
- Otherwise give the chosen pair a new id, one more than the largest id so far. Replace every occurrence of the pair with that id, scanning from left to right. After a replacement, continue after the replaced pair, so replacements never overlap.

When you stop, return the list of token ids.

## Constraints
- `1 <= text.length <= 5000`
- `text` contains only lowercase letters `a` to `z` and spaces
- `1 <= threshold <= 10`
