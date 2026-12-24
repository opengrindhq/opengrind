You get two lists of positive integers. `spells` holds the strength of each spell, and `potions` holds the strength of each potion. Neither list is in any special order, and strengths can repeat. You also get an integer `success`.

A spell and a potion make a successful pair when their product is at least `success`.

<figure data-figure="question"></figure>

For each spell, count the potions that make a successful pair with it. Return the counts in the same order as the spells.

## Constraints

- `1 <= spells.length, potions.length <= 10^5`
- `1 <= spells[i], potions[i] <= 10^5`
- `1 <= success <= 10^10`
