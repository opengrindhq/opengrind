You are given an even number of players. `skill[i]` is the skill of player `i`. The skills come in no particular order, and several players may have the same skill.

Split all the players into teams of two so that every team has the same total skill.

<figure data-figure="question"></figure>

Multiply the two skills in each team, and return the sum of these products. Every split that works gives the same sum. If no split works, return `-1`.

## Constraints

- `2 <= skill.length <= 10^5`
- `skill.length` is even.
- `1 <= skill[i] <= 1000`
