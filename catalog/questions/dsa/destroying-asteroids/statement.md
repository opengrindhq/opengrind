A planet has a starting mass, `mass`. A list `asteroids` gives the mass of each asteroid, where `asteroids[i]` is the mass of asteroid `i`.

The planet meets the asteroids one at a time, in any order you choose. When it meets an asteroid whose mass is at most its own, it destroys that asteroid and gains the asteroid's mass. If an asteroid is heavier than the planet, the planet is destroyed.

Return `true` if the planet can destroy every asteroid, and `false` otherwise.

## Constraints

- `1 <= mass <= 10^5`
- `1 <= asteroids.length <= 10^5`
- `1 <= asteroids[i] <= 10^5`
