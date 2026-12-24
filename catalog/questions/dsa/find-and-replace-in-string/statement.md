You have a string `s` and `k` edits. Edit `i` has a start position `indices[i]`, a text to look for `sources[i]`, and a replacement `targets[i]`.

If `sources[i]` appears in the original `s` starting exactly at position `indices[i]`, replace that stretch with `targets[i]`. If it does not, the edit does nothing.

All edits happen at the same time. Every check uses the original `s`, so no edit changes what another one sees.

<figure data-figure="question"></figure>

Return the string after all the edits.

The edits can come in any order, and two of them can have the same start position. The stretches that really get replaced never overlap.

## Constraints

- `1 <= s.length <= 1000`
- `1 <= k <= 100`, where `k == indices.length == sources.length == targets.length`
- `0 <= indices[i] < s.length`
- `1 <= sources[i].length, targets[i].length <= 50`
- `s` and `sources[i]` contain only lowercase English letters. `targets[i]` contains only English letters.
