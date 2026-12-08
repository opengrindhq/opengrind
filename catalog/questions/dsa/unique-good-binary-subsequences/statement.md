You get a binary string `binary` made of the characters 0 and 1. A subsequence is what you get by deleting some characters, or none, and keeping the rest in their original order.

A subsequence is good when it is not empty and does not start with a 0. The one exception is the single string `0`, which is good.

Count the distinct good subsequences. Two subsequences with the same characters count once. Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= binary.length <= 10^5`
- `binary` holds only the characters 0 and 1.
