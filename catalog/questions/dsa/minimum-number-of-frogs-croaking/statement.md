Several frogs croak at the same time, so the letters of their calls end up mixed together in one string, `croak_of_frogs`. A call is the word `croak`: a frog prints `c`, then `r`, then `o`, then `a`, then `k`. A frog can call more than once, but it finishes one call before it starts the next. Different frogs can be partway through their calls at the same moment.

<figure data-figure="question"></figure>

Return the fewest frogs that could have made the whole string. If the string cannot be split into complete calls, return -1.

## Constraints

- `1 <= croak_of_frogs.length <= 10^5`
- Every letter of `croak_of_frogs` is `c`, `r`, `o`, `a` or `k`.
