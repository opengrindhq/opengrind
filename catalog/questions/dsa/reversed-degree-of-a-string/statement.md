Every lowercase letter has a weight. The letter `a` weighs 26, the letter `b` weighs 25, and so on. The weight goes down by one for each step along the alphabet, so `z` weighs 1.

The reverse degree of `s` is found like this. Take each letter, multiply its weight by its position in the string, counting positions from 1 at the left. Add up all these products.

Return the reverse degree of `s`.

## Constraints

- `1 <= s.length <= 1000`
- `s` contains only lowercase English letters.
