You have a binary string `s`, made only of the characters `0` and `1`. You may use two kinds of operation, in any order and as many times as you like:

- Rotate: take the first character off the front and add it to the end. This costs nothing.
- Flip: pick one character and change it from `0` to `1`, or from `1` to `0`. Each flip costs one.

A string is alternating when no two neighbouring characters are equal. So `0101` and `101` are alternating, but `0011` is not.

Return the fewest flips needed to make `s` alternating.

## Constraints

- `1 <= s.length <= 10^5`
- `s` holds only the characters `0` and `1`.
