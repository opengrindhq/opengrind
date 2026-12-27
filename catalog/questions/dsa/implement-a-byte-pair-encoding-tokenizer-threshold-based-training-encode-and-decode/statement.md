You are given a text and a threshold. Turn the text into a list of numbered tokens by joining pairs of neighbours that occur often, and return the token ids.

Start with one token per character. Number the distinct characters of the text from 0 in sorted order. A space sorts before every letter. In `abcabc`, `a` is 0, `b` is 1 and `c` is 2.

<figure data-figure="question"></figure>

Then repeat these steps on the current list:

1. Count every pair of adjacent tokens. Pairs may overlap, so `aaa` holds the pair `a`, `a` twice. If the list has no pair, stop.
2. Choose the pair with the highest count. If several tie, choose the one whose first occurrence starts earliest in the current list.
3. If that count is below the threshold, stop.
4. Otherwise give the pair a new id, one more than the largest id so far. Scan the list from left to right and replace each occurrence with the new id. Continue after the replaced pair, so replacements never overlap.

Return the list as it stands when you stop.

## Constraints

- `1 <= text.length <= 5000`
- `text` contains only lowercase letters `a` to `z` and spaces
- `1 <= threshold <= 10`
