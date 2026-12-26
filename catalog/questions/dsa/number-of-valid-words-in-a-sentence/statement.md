A sentence is made of lowercase letters, digits, hyphens (`-`), the punctuation marks `!`, `.` and `,`, and spaces.

Spaces split the sentence into tokens. One or more spaces may sit between two tokens. Leading and trailing spaces create no token.

A token is a valid word when all three of these hold:

- It has no digits. Every character is a lowercase letter, a hyphen or a punctuation mark.
- It has at most one hyphen. If it has one, the characters on both sides of the hyphen are lowercase letters.
- It has at most one punctuation mark. If it has one, that mark is the last character of the token.

For example, `co-op!` and `hi,` are valid words. `a!b` is not, because its punctuation mark is not at the end.

Return the number of valid words in the sentence.

<figure data-figure="question"></figure>

## Constraints

- `1 <= sentence.length <= 1000`
- `sentence` contains only lowercase letters, digits, spaces, `-`, `!`, `.` and `,`.
- The sentence has at least one token.
