You are given a chemical formula as a string. Return how many times each element appears in it.

A formula is made of these parts, one after another:

- **An element name:** one capital letter, then zero or more lowercase letters.
- **A group:** a formula inside `(` and `)`. Groups can hold other groups.

A number right after a name or a `)` says how many copies there are. It is always 2 or more. With no number, there is one copy.

<figure data-figure="question"></figure>

Write the answer as one string. List each element once, in alphabetical order; a name that is the start of a longer name comes first. After each name, write its total, but only if it is more than 1. Every total fits in a 32-bit integer.

## Constraints

- `1 <= formula.length <= 1000`
- `formula` consists of English letters, digits, `(` and `)`.
- `formula` is always valid.
