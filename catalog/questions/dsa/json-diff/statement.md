You are given two strings, `a` and `b`. Each one holds a flat JSON object: its keys are quoted and its values are integers.

Return every key that appears in both objects with different values. Leave out keys that only one object has. Return the keys as a list, sorted in ascending order.

Each object is written as `{"key": value, "key": value}`, with entries separated by `, `. An object with no entries is written `{}`.

## Constraints

- Each string holds at most 20,000 entries.
- Keys are 1 to 4 lowercase letters, from `a` to `z`. No key repeats within an object.
- Values are integers from `-10^9` to `10^9`.
- Each string follows the format above exactly.
