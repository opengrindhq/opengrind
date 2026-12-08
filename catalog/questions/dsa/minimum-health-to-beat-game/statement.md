You play through a set of levels in order. `damage[i]` is the health you lose on level `i`. You have one use of armor for the whole game, and you may spend it on any single level. On that level the armor cuts the damage by up to `armor`, but the damage never drops below zero.

Your health must stay above zero at all times. Return the smallest starting health that lets you beat every level.

## Constraints

- `1 <= damage.length <= 10^5`
- `0 <= damage[i] <= 10^4`
- `0 <= armor <= 10^4`
