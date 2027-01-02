A row of wizards brews potions, one after another. Wizard `i` has skill `skill[i]`, and potion `j` has mana `mana[j]`. Wizard `i` works on potion `j` for `skill[i] * mana[j]` units of time.

- Every potion goes through all the wizards, from first to last.
- A potion never waits between two wizards. When one wizard finishes it, the next must start on it at once.
- Each wizard works on one potion at a time, and takes the potions in the order given.

A potion may wait before it starts down the row.

<figure data-figure="question"></figure>

The first potion starts at time 0. Return the earliest time at which the last wizard can finish the last potion.

## Constraints

- `1 <= skill.length <= 5000`
- `1 <= mana.length <= 5000`
- `1 <= skill[i] <= 5000`
- `1 <= mana[j] <= 5000`
