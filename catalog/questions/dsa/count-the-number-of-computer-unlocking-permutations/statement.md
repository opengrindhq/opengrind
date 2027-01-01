There are `n` computers, numbered from 0 to `n - 1`. Computer `i` has a password of complexity `complexity[i]`. Only computer 0 is unlocked at the start.

You unlock the others one at a time. Computer `i` can be unlocked with the password of a computer `j` when all of these hold:

- computer `j` is already unlocked,
- `j < i`,
- `complexity[j] < complexity[i]`, strictly.

An order lists every computer once, in the order they are unlocked. It always begins with computer 0. Return how many orders are possible, modulo `10^9 + 7`. If some computer can never be unlocked, no order is possible and the answer is 0.

Complexities can repeat.

<figure data-figure="question"></figure>

## Constraints

- `2 <= complexity.length <= 10^5`
- `0 <= complexity[i] <= 10^9`
