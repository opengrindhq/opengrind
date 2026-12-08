Each hero has a power level. Each monster has a power level and a coin reward. A hero may take on any monster that is not stronger than the hero, meaning the monster's power does not exceed the hero's, and gains that monster's coins. Heroes do not affect each other: a monster that one hero has taken on is still there for every other hero. For each hero, report the sum of the coins it gathers.

The input is three lists. `heroes[j]` is the power of hero `j`. `monsters[i]` is the power of monster `i`, and `coins[i]` is the reward for monster `i`. Return a list with one value per hero, in the same order as `heroes`.

## Constraints

- `1 <= heroes.length <= 10^5`
- `1 <= monsters.length <= 10^5`
- `coins.length` equals `monsters.length`
- `0 <= heroes[j] <= 10^9` and `0 <= monsters[i] <= 10^9`
- `0 <= coins[i] <= 1000`
