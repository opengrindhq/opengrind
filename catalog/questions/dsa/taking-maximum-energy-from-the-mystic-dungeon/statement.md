There are `n` magicians standing in a line, numbered from `0` to `n - 1`, where `n` is `energy.length`. Magician `i` gives you `energy[i]` energy. If that number is negative, you lose energy instead.

Choose any magician to start with and take their energy. Then move `k` places ahead in the line, and take the energy there. Keep going until the next stop would be past the end of the line. You can't stop early or skip a stop.

<figure data-figure="question"></figure>

Return the largest total energy you can collect. It can be negative, because you must start somewhere.

## Constraints

- `2 <= energy.length <= 10^5`
- `-1000 <= energy[i] <= 1000`
- `1 <= k <= energy.length - 1`
