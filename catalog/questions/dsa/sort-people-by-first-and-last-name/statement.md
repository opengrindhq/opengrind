You are given a list of people. Each person is a pair of strings: a first name, then a last name.

Return the people sorted by first name. When two people have the same first name, the one with the smaller last name comes first.

Names are compared one letter at a time by character code, so uppercase letters come before lowercase ones, and a name that is a prefix of a longer name comes first.

Return the sorted list. Each person stays a two-item pair.

## Constraints

- `1 <= people.length <= 100000`
- Each person has exactly two names: a first name and a last name.
- Each name has between 1 and 20 letters, `A` to `Z` or `a` to `z`.
