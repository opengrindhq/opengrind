Given a string `s` of length `n`, whose letters are all `X` or `Y`, choose a window that runs from index `i` through index `j`, where `i` is at most `j`. Every letter inside the window switches sides: an `X` becomes a `Y`, and a `Y` becomes an `X`. Letters outside the window are left alone.

The switch must happen exactly once, so the window can never be empty. Return the highest count of `X` letters that the string can reach after this single switch.

## Constraints

- `1 <= s.length <= 10^6`
- `s` contains only the characters `X` and `Y`