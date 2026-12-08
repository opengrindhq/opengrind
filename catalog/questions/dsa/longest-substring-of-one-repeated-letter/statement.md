You start with a string `s` of lowercase letters. Then a series of single-letter edits follows, given as two parallel inputs: `query_characters`, a string of letters, and `query_indices`, a list of positions. Edit `i` replaces the letter at position `query_indices[i]` with `query_characters[i]`. The edits are cumulative: each one starts from the string the previous one left behind.

After each edit, record the length of the longest substring made of a single letter repeated. A letter on its own counts as a substring of length 1.

Return the recorded lengths in the order the edits were applied.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters
- `1 <= query_characters.length == query_indices.length <= 10^5`
- `query_characters` contains only lowercase English letters
- `0 <= query_indices[i] < s.length` for every `i`
