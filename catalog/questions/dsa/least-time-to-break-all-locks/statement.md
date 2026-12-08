Bob is trapped in a dungeon and must break `n` locks, in whatever order he likes. Lock `i` needs `strength[i]` units of energy from his sword before it breaks.

The sword starts with 0 energy and a factor `x` of 1. Every minute, the energy goes up by the current factor. Bob breaks a lock in the first minute the energy is at least that lock's strength. Right after a break, the energy drops back to 0 and the factor goes up by `k`. The next lock starts again from 0 energy with the new factor.

Return the least number of minutes Bob needs to break every lock.

## Constraints

- `n == strength.length`
- `1 <= n <= 8`
- `1 <= k <= 10`
- `1 <= strength[i] <= 10^6`
