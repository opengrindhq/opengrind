Each item is a list of three strings: its type, its color and its name, in that order. A rule is made of a key and a value. The key is `type`, `color` or `name`, and it says which field of an item to look at. An item matches the rule when that field equals the rule's value. The other two fields don't matter.

Return how many items match the rule. Identical items each count. If no item matches, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= items.length <= 10^4`
- Each item has exactly three strings, and every string has between 1 and 10 lowercase letters.
- `rule_key` is `type`, `color` or `name`.
- `rule_value` has between 1 and 10 lowercase letters.
