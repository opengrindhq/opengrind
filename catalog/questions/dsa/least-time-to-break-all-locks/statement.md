Bob is trapped in a dungeon and must break `n` locks, in any order he likes. Lock `i` breaks once his sword holds at least `strength[i]` energy.

The sword starts with 0 energy and a factor of 1. Every minute, its energy goes up by the current factor. Bob breaks one lock at a time, in the first minute the energy is at least that lock's strength.

After each break, the energy drops back to 0, so nothing is left over, and the factor goes up by `k`.

Return the least number of minutes Bob needs to break every lock.

<figure data-figure="question"></figure>

Two locks may have the same strength.

## Constraints

- `n == strength.length`
- `1 <= n <= 8`
- `1 <= k <= 10`
- `1 <= strength[i] <= 10^6`
