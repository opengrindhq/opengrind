Sinbad starts at point `0` of a row of `N` points, numbered `0` to `N - 1`, with `start_energy` energy. He wants to reach point `N - 1`.

Each move goes from point `i` to point `i + 1`, and its cost depends on `wind[i]`:

- If `wind[i]` is positive, the cost is 0.
- If `wind[i]` is zero, the cost is 1.
- If `wind[i]` is negative, the cost is 1 plus the absolute value of `wind[i]`.

Sinbad can make a move only if his energy is at least its cost. He then pays the cost and gains `energy[i + 1]` from the point he reaches. Each point's energy is gained once, on arrival. The energy at point `0` is never gained, because he starts there. If his energy is less than the cost, he is stuck and the journey fails.

`wind[N - 1]` is never used.

Return the energy Sinbad has when he reaches point `N - 1`. If he gets stuck before then, return `-1`. If `N` is 1, he starts at the last point, so return `start_energy`.

## Constraints

- `1 <= N <= 10^5`
- `energy` and `wind` both have length `N`
- `0 <= energy[i] <= 10^4`
- `-10^4 <= wind[i] <= 10^4`
- `0 <= start_energy <= 10^4`
