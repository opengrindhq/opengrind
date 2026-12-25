A planet has a starting mass, `mass`. A list `asteroids` gives the mass of each asteroid. Masses can repeat.

The planet meets the asteroids one at a time, in any order you choose. If the asteroid's mass is at most the planet's mass, the asteroid is destroyed and its mass is added to the planet. If the asteroid is heavier, the planet is destroyed.

<figure data-figure="question"></figure>

Return `true` if the planet can destroy every asteroid, and `false` otherwise.

## Constraints

- `1 <= mass <= 10^5`
- `1 <= asteroids.length <= 10^5`
- `1 <= asteroids[i] <= 10^5`
