Each character in a game has two values: an attack and a defense. A character is weak when some other character is higher on both, strictly. A tie does not count, so the other character must beat it on attack and on defense by at least one point each.

You get a list of characters, one pair of values each. Return how many of them are weak.

## Constraints

- `2 <= properties.length <= 10^5`
- `properties[i].length == 2`
- `1 <= attack_i, defense_i <= 10^5`
