Consider a string `s` with `n` characters, all of them one of the letters `Q`, `W`, `E` or `R`.

Call the string fair when all four letters occur the same number of times, which is `n / 4` each.

Pick a stretch of consecutive characters and overwrite every character in it with a letter of your choice. The stretch keeps its length. Report the length of the shortest stretch that makes the string fair. When the string is fair already, the answer is 0.

## Constraints

- `n` is a multiple of 4, and `4 <= n <= 10^5`
- `s` contains only the letters `Q`, `W`, `E` and `R`
