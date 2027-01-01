You are given an integer `n`. Build a list of `n` different integers, each between 1 and 60000 inclusive.

The list is cool when both of these hold:
- The gcd (greatest common divisor) of the whole list is 1.
- Let `M` be the sum of the list. Every number in it shares a factor greater than 1 with `M`.

Return any cool list of length `n`, in any order. If there is none, return `[-1]`.

The picture shows one cool list for the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 40000`
