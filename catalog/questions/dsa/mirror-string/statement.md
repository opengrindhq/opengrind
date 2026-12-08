A string is mirror-symmetric when, after reversing it and replacing each letter with its mirror image, you get the same string.

Only some uppercase letters have a mirror image that looks like the letter itself: `A`, `H`, `I`, `M`, `O`, `T`, `U`, `V`, `W`, `X` and `Y`. Any other letter has no matching mirror image, so a string containing one of them can't be mirror-symmetric.

Given the string `s`, return `true` if it is mirror-symmetric, and `false` otherwise.

## Constraints

- `1 <= length of s <= 10^5`
- `s` contains only uppercase English letters
