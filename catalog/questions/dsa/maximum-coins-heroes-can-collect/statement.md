Each hero has a power. Each monster has a power and a coin reward. A hero beats every monster whose power is at most the hero's own, and collects its coins.

`heroes[j]` is the power of hero `j`. `monsters[i]` is the power of monster `i`, and `coins[i]` is its reward. Powers can repeat, and no list is in any special order.

<figure data-figure="question"></figure>

Heroes don't affect each other: every hero faces all the monsters, and each monster's coins count for every hero that beats it.

Return a list with the total coins of each hero, in the same order as `heroes`. A hero that beats no monster gets 0.

## Constraints

- `1 <= heroes.length <= 10^5`
- `1 <= monsters.length <= 10^5`
- `coins.length` equals `monsters.length`
- `0 <= heroes[j] <= 10^9` and `0 <= monsters[i] <= 10^9`
- `0 <= coins[i] <= 1000`
