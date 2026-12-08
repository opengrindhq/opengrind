Bob is fighting `n` enemies. Enemy `i` deals `damage[i]` points of damage to Bob every second for as long as it is alive. Enemy `i` starts with `health[i]` health, and it is alive while its health is above `0`.

Every second, two things happen in this order:

- Every enemy that is still standing hits Bob for its damage.
- Bob selects a living enemy and hits it for `power`.

Bob may pick the enemies in any order he likes. Return the smallest total damage Bob can take before all the enemies are dead.

## Constraints

- `1 <= power <= 10^4`
- `damage` and `health` have the same length `n`, with `1 <= n <= 10^5`.
- `1 <= damage[i] <= 10^4`
- `1 <= health[i] <= 10^4`
