You start with an empty string. Each move is one of these:

- **Append:** add one lowercase letter of your choice to the end of the current string.
- **Double:** add a copy of the whole current string to its end. If the current string is `T`, it becomes `TT`.

Given a string `s`, return the fewest moves that build exactly `s`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(s) <= 10^5`
- `s` contains only lowercase English letters
