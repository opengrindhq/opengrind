You are given two expressions, `s1` and `s2`. They are made of lowercase letters, plus signs, minus signs and round brackets. Each letter stands for a number you don't know. The same letter stands for the same number everywhere.

A minus sign in front of a bracket subtracts the value of the whole bracket. An expression or a bracket can also start with a sign, as in `-a+b` or `a-(-b)`.

<figure data-figure="question"></figure>

Return `true` if the two expressions give the same result for every choice of numbers, and `false` if they don't.

## Constraints

- `1 <= len(s1) <= 1000`
- `1 <= len(s2) <= 1000`
- Both strings use only the letters `a` to `z`, plus signs, minus signs and round brackets.
- Both strings are valid: brackets are balanced and never empty, a sign stands between any two terms, and every sign sits in front of a letter or a bracket.
