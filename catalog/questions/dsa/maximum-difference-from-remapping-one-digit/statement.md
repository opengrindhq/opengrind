You are given a whole number `num`. A helper picks one digit from 0 to 9 and replaces every copy of it in `num` with another digit from 0 to 9. The helper may also replace a digit with itself, which changes nothing.

The helper makes two separate choices, one for the largest result and one for the smallest. Return the difference between those two results.

A result can start with zeros. Read it as a plain number, so `0080` is `80`.

## Constraints

- `1 <= num <= 10^8`
