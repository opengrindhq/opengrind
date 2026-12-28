You get a string `binary` made of the characters 0 and 1. Delete any of its characters, or none, and keep the rest in their original order. What is left spells a string, called a subsequence of `binary`.

A subsequence is good when it starts with a 1. The single string `0` is good too. Nothing else is: `00` and `01` start with a 0, and the empty string does not count.

Count the different good subsequences. Two ways that spell the same string count once.

<figure data-figure="question"></figure>

The count can be very large, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= binary.length <= 10^5`
- `binary` holds only the characters 0 and 1.
