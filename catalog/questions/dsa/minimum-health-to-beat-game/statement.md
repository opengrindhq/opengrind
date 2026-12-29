A game has a row of levels, and you play them in order. Level `i` takes `damage[i]` from your health.

You have one piece of armor. You may use it on one level, whichever you like. It lowers that level's damage by `armor`, but never below zero.

<figure data-figure="question"></figure>

Your health must stay above zero the whole time, the end of the last level included. Return the smallest starting health, a whole number, that gets you through every level.

## Constraints

- `1 <= damage.length <= 10^5`
- `0 <= damage[i] <= 10^4`
- `0 <= armor <= 10^4`
