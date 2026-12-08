You have two strings `source` and `target` of the same length `n`. You also have three lists `original`, `changed` and `cost` of the same length. Rule `i` says that the text `original[i]` can be replaced by the text `changed[i]` at a price of `cost[i]`. The two texts of a rule have the same length.

You start with `source`. One operation picks a stretch of the current string whose text is exactly some rule's `original`. It replaces that stretch with the rule's `changed` text and pays the rule's cost. You may do any number of operations, one after another.

Any two operations must either work on positions that do not overlap at all, or work on exactly the same positions. Stretches that partly overlap are not allowed.

Return the least total cost that turns `source` into `target`, or `-1` if that cannot be done.

## Constraints

- `1 <= source.length == target.length <= 1000`
- `source` and `target` contain only lowercase English letters
- `1 <= cost.length == original.length == changed.length <= 100`
- `1 <= original[i].length == changed[i].length <= source.length`
- `original[i]` and `changed[i]` contain only lowercase English letters
- `original[i] != changed[i]`
- `1 <= cost[i] <= 10^6`
