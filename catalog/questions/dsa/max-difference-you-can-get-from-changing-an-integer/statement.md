You are given a positive integer `num`. One operation works like this:

- Choose two digits `x` and `y`, each from 0 to 9. They may be the same.
- Replace every `x` in `num` with `y`. If `num` has no `x`, nothing changes.
- The result must not start with 0. So it can't be 0 either.

Apply the operation twice, each time starting from the original `num`. Call the first result `a` and the second result `b`. Return the largest possible value of `a - b`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= num <= 10^8`
