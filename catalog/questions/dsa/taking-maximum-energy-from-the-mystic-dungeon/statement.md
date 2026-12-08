There are `n` magicians standing in a line (`n` is `energy.length`), numbered from `0` to `n - 1`. Magician `i` gives you `energy[i]`. A negative value means that magician takes energy from you.

You choose any magician to start with. You absorb that magician's energy, then you are sent `k` places further along the line and absorb the energy there. You keep going this way until the next stop would be past the end of the line. Every magician you land on counts, whether the energy is positive or negative.

Return the largest total energy you can collect by choosing a starting magician.

## Constraints

- `2 <= energy.length <= 10^5`
- `-1000 <= energy[i] <= 1000`
- `1 <= k <= energy.length - 1`
