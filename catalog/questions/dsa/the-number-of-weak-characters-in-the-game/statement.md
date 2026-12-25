Each character in a game has an attack and a defense. A character is weak when some other character has a strictly higher attack and a strictly higher defense. An equal value is not higher, so a tie on either one is not enough.

You are given `properties`, where `properties[i]` is `[attack, defense]` for character `i`. Two characters may have the same values.

<figure data-figure="question"></figure>

Return how many characters are weak. If none are, return 0.

## Constraints

- `2 <= properties.length <= 10^5`
- `properties[i].length == 2`
- `1 <= attack_i, defense_i <= 10^5`
