You have `current_energy` energy and a list of enemies, `enemy_energies`. Beating enemy `i` costs `enemy_energies[i]` energy. You start with 0 points, and no enemy is marked.

You may repeat these two actions in any order:

- Attack an unmarked enemy that you can afford, meaning your energy is at least its cost. Your energy drops by that enemy's cost and you gain 1 point. The enemy stays unmarked.
- Once you have at least 1 point, mark an unmarked enemy. Your energy rises by that enemy's cost. A marked enemy can't be attacked or marked again.

Return the most points you can have at the end.

## Constraints

- `1 <= enemy_energies.length <= 10^5`
- `1 <= enemy_energies[i] <= 10^9`
- `0 <= current_energy <= 10^9`
