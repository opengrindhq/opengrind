Several frogs croak at the same time, so the letters of their calls end up mixed together in one string. A call is the word `croak`: a frog prints `c`, then `r`, then `o`, then `a`, then `k`, in that order. A frog finishes one call before it starts another. Different frogs can be partway through their calls at the same moment.

Return the fewest frogs that could have made the whole string. If the string cannot be split into complete calls, return -1.

## Constraints

- `1 <= croak_of_frogs.length <= 10^5`
- Every letter of `croak_of_frogs` is `c`, `r`, `o`, `a` or `k`.
