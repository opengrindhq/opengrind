Bob is fighting `n` enemies. Enemy `i` starts with `health[i]` health and is alive while its health is above `0`. Bob's hits all have the same strength, `power`.

Every second, two things happen in this order:

- Every living enemy `i` deals `damage[i]` damage to Bob.
- Bob chooses one living enemy and takes `power` off its health.

So an enemy still hurts Bob in the second it dies. Bob may choose the enemies in any order. Return the smallest total damage he can take before every enemy is dead.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= power <= 10^4`
- `damage` and `health` have the same length `n`, with `1 <= n <= 10^5`.
- `1 <= damage[i] <= 10^4`
- `1 <= health[i] <= 10^4`
- All values are integers.
