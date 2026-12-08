Every lowercase letter has a cost. A letter listed in `chars` costs the matching entry of `vals`: the letter `chars[i]` costs `vals[i]`. Any other letter costs its place in the alphabet, so `a` costs 1, `b` costs 2, and `z` costs 26.

The cost of a piece of `s` is the sum of the costs of its letters. A piece is any run of letters that sits together in `s`. The empty piece costs 0.

Return the highest cost of any piece of `s`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters.
- `1 <= chars.length <= 26`
- `chars` contains distinct lowercase English letters.
- `vals.length == chars.length`
- `-1000 <= vals[i] <= 1000`
