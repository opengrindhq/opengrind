A chemical formula is a string of element names, counts and brackets. An element name is one capital letter, followed by zero or more lowercase letters. A count is a run of digits written right after a name or a closing bracket. A count is always 2 or more. A count of 1 is never written, so a name with no digits after it appears once.

Two formulas written one after another also form a formula. A formula inside brackets, followed by an optional count, stands for that many copies of the formula inside.

Return the total number of each element in the formula. List the element names in alphabetical order, comparing letter by letter; a name that is the start of a longer name comes first. After each name, write its total if the total is more than 1. Every total fits in a 32-bit integer.

## Constraints

- `1 <= formula.length <= 1000`
- `formula` consists of English letters, digits, `(` and `)`.
- `formula` is always valid.
