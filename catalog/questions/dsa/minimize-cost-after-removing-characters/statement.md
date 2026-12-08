You are given a string `s` of lowercase letters and an integer `m`. You may remove at most `m` letters from `s`. You may also remove fewer. The letters that remain keep their counts, so only the number of each letter left matters.

The cost of what remains is the sum, over each distinct letter, of the square of how many times that letter remains.

Return the smallest cost you can reach.

## Constraints

- `1 <= len(s) <= 10^5`
- `s` contains only the lowercase letters `a` to `z`
- `0 <= m <= 10^5`
- The answer can be larger than a 32-bit integer.
