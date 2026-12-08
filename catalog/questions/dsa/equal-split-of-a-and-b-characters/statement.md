Given a string `text` made only of the letters `a` and `b`. The number of `a` letters is even, and so is the number of `b` letters.

Choose two cut positions `i` and `j`, where `0 <= i < j <= n` and `n` is the length of the string. Alice takes the characters from position `i` up to position `j`, not including `j`. Bob takes all the other characters, in their original order.

The split is fair when Alice and Bob each get the same number of `a` letters and the same number of `b` letters.

Return `[i, j]`, the two cut positions. If several pairs are fair, return the one with the smallest `i`, and among those, the one with the smallest `j`. The counts guarantee that at least one fair pair exists.

## Constraints

- `2 <= len(text) <= 10^5`
- `text` contains only the letters `a` and `b`
- The number of `a` letters and the number of `b` letters are both even.
