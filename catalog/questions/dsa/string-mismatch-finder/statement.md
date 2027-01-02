You are given two strings, `s1` and `s2`, of the same length. Find every index where their characters differ.

<figure data-figure="question"></figure>

Two characters match only when they are exactly the same. So `a` and `A` differ, and spaces and symbols count like any other character.

Return the indices where the strings differ, counting from 0, from smallest to largest. If the two strings are identical, return `[-1]`.

## Constraints

- `1 <= len(s1) == len(s2) <= 10^5`
- Each string holds only ASCII characters, such as letters, digits, spaces and symbols.
