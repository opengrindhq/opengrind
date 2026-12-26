You get a string `pattern` made only of the characters `0`, `1` and `?`. Replace every `?` with `0` or `1`. Each `?` gets its own digit, whatever the others get, and the other characters stay as they are.

Return every string you can make this way, sorted from lexicographically smallest to largest. If there is no `?`, return a list holding just `pattern`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(pattern) <= 30`
- `pattern` contains only `0`, `1` and `?`
- `pattern` contains at most 14 `?` characters
