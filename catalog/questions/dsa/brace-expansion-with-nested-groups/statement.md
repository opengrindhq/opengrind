An expression built from lowercase letters, commas and curly braces stands for a set of words. Let `R(expr)` be the set of words that `expr` stands for. The rules are:

- A single lowercase letter stands for the set that holds only that letter.
- A group in braces, `{e1,e2,...}`, with two or more parts separated by commas, stands for the union of its parts. A part can be letters, groups, or several of them written next to each other, and no part is empty. A word that appears in more than one part is kept once.
- Two parts written next to each other stand for every word made by taking one word from the first part and one word from the second part, with the first word in front.

Given an expression, return the sorted list of distinct words it stands for. Words are sorted the usual way for strings, so a word comes before any longer word that starts with it.

## Constraints

- `1 <= expression.length <= 60`
- `expression` contains only `{`, `}`, `,` and lowercase English letters
- `expression` follows the rules above
