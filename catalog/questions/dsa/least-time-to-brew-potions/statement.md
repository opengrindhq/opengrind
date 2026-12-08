A row of wizards must brew potions, one after another. Wizard `i` has skill `skill[i]`, and potion `j` has mana `mana[j]`. Wizard `i` needs `skill[i] * mana[j]` time units to work on potion `j`.

Every potion goes through the wizards from first to last. As soon as a wizard finishes a potion, the potion moves on to the next wizard, so a potion never waits between two wizards. A wizard may wait before starting a potion, and each wizard handles the potions in order, one at a time.

Start the first potion at time 0. Return the earliest time at which the last wizard finishes the last potion.

## Constraints

- `1 <= skill.length <= 5000`
- `1 <= mana.length <= 5000`
- `1 <= skill[i] <= 5000`
- `1 <= mana[j] <= 5000`
