A message is encoded by turning each letter into a number: `A` is 1, `B` is 2, up to `Z` is 26. To decode a string of digits, split it into groups, and map each group back to a letter. A group must be a number from 1 to 26 with no leading zero, so `06` is not a code.

The string may also contain stars. A star stands for any digit from 1 to 9. It never stands for 0.

Count the ways to decode the string. A way is a choice of digits for the stars, together with a split of the string into groups that each decode to a letter. Return the count modulo 10^9 + 7.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the digits `0` to `9` and the character `*`.
