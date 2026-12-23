You are given two strings, `text` and `pattern`. Count the positions in `text` where `pattern` starts.

Occurrences may overlap, and each one counts. If `pattern` never appears, or is longer than `text`, return `0`.

<figure data-figure="question"></figure>

Aim for time linear in the combined length of the two strings. The tests check only the count.

## Constraints

- `1 <= text.length <= 10^4`
- `1 <= pattern.length <= 10^4`
- Both strings contain only lowercase English letters.
