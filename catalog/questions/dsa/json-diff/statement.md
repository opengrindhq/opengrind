You are given two strings, `a` and `b`. Each holds one flat JSON object, with quoted keys and integer values.

<figure data-figure="question"></figure>

Return the keys that appear in both objects with different values, sorted in ascending alphabetical order. If there are none, return an empty list.

Each object is written as `{"key": value, "key": value}`, with one space after each colon and each comma. An object with no entries is written `{}`. The entries can be in any order, and the same key can sit at a different place in each object.

## Constraints

- Each object has 0 to 20,000 entries.
- Each key is 1 to 4 lowercase letters, `a` to `z`. No key repeats within an object.
- Each value is an integer from `-10^9` to `10^9`.
