You and a friend play a guessing game with digit strings. Your friend writes a secret string of digits. You guess another string of the same length, and for each guess you give a hint with two counts:

- The number of bulls: positions where the guess and the secret hold the same digit.
- The number of cows: digits in the guess that also appear in the secret but in a different position. Each digit in the secret can be paired with at most one digit in the guess, and digits that already form a bull do not count again.

Report the result as one string shaped like `xAyB`: the bull count, then `A`, then the cow count, then `B`. Either string may repeat digits.

## Constraints

- `1 <= secret.length <= 1000`
- `guess.length == secret.length`
- `secret` and `guess` contain only the digits `0` to `9`
