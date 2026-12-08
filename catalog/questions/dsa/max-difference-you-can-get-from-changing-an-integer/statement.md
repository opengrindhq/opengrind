You are given a positive integer `num`. One operation chooses two digits `x` and `y`, where `y` may equal `x`, and replaces every digit `x` in `num` with `y`. An operation is allowed only when its result has no leading zero and is not 0. Choosing a digit that does not appear in `num` changes nothing.

Apply the operation twice, and each time start from the original `num`. Call the result of the first application `a` and the result of the second `b`. Return the largest value that `a - b` can have.

## Constraints

- `1 <= num <= 10^8`
