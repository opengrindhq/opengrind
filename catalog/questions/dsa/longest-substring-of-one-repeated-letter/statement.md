You are given a string `s` of lowercase letters and a list of edits to make to it, in order.

The edits come as two inputs of the same length: a string `query_characters` and a list `query_indices`. Edit `i` replaces the letter at position `query_indices[i]` with `query_characters[i]`. Positions start at 0. Each edit changes the string the edit before it left. The new letter may be the one already there.

<figure data-figure="question"></figure>

After each edit, find the longest substring made of one repeated letter. A single letter counts, with length 1.

Return the list of these lengths, one for each edit, in order.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters
- `1 <= query_characters.length == query_indices.length <= 10^5`
- `query_characters` contains only lowercase English letters
- `0 <= query_indices[i] < s.length` for every `i`
