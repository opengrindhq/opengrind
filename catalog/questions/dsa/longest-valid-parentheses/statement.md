You get a string made only of the characters `(` and `)`. A piece of the string is balanced when every opening bracket has a closing bracket after it, and the pairs nest properly. So `()` and `(())` are balanced, but `)(` and `((` are not.

Find the longest piece of the string, made of neighbouring characters, that is balanced. Return its length. If no piece is balanced, return 0.

## Constraints

- `0 <= len(s) <= 3 * 10^4`
- Each character of `s` is `(` or `)`
