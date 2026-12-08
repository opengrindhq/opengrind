Two expressions are written with lowercase letters as operands, plus signs, minus signs and round brackets. Each letter stands for a number that is not known in advance.

Decide whether the two expressions give the same result for every choice of numbers for the letters. Work out brackets first, as usual. A minus sign in front of a bracket flips the sign of every term inside it, and a minus sign in front of a single letter negates that letter.

Return `true` if the two expressions are equivalent, and `false` if they are not. Each call checks one pair of expressions.

## Constraints

- `1 <= len(s1) <= 1000`
- `1 <= len(s2) <= 1000`
- Both strings use only the letters `a` to `z`, plus signs, minus signs and round brackets.
- Both strings are valid: brackets are balanced, and every sign sits in front of a letter or a bracket.
