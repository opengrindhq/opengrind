You have a string `s` and a list of `k` edits. Edit `i` has a start position `indices[i]`, a text to look for `sources[i]`, and a replacement text `targets[i]`.

An edit checks the original string `s`. If `sources[i]` appears in `s` starting at position `indices[i]`, that stretch of `s` is replaced by `targets[i]`. If it does not appear there, the edit does nothing.

Every check uses the original string, so an edit never moves the positions another edit looks at. The stretches that get replaced never overlap, so two edits that both match never share a position. Edits that do not match can sit anywhere, even at the same index as another edit.

Return the string after all the edits.

## Constraints

- `1 <= s.length <= 1000`
- `1 <= k <= 100`, where `k == indices.length == sources.length == targets.length`
- `0 <= indices[i] < s.length`
- `1 <= sources[i].length, targets[i].length <= 50`
- `s`, `sources[i]` and `targets[i]` contain only lowercase English letters.
