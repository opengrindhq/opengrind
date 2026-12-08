You are given an arithmetic expression as a string, and a list of variables whose values are known. Expand the expression and return the terms that remain.

The expression holds non-negative integers, lowercase variable names, the operators `+`, `-` and `*`, and round brackets. Each number, name, operator and bracket is a separate token, and tokens are separated by a single space. Multiplication binds tighter than addition and subtraction, and brackets are worked out first. A variable listed in `evalvars` takes the value at the same position in `evalints`. Every other variable stays unknown.

Return the terms, written as follows.

- A term with a nonzero coefficient is written as its coefficient, then `*`, then its unknown variables in alphabetical order, each joined by `*`. A variable that appears twice is written twice, as in `2*a*a*b`. A coefficient of 1 or -1 is still written.
- A term with no unknown variables is written as just its number.
- The degree of a term is how many variable factors it has, counting repeats. Terms with a higher degree come first. Terms of the same degree are ordered by their variable names, comparing one name at a time, alphabetically. The coefficient plays no part in this order.
- A term whose coefficient comes to 0 is left out. If every term is left out, return an empty list.

Every intermediate result fits in a 32-bit signed integer.

## Constraints

- `1 <= expression.length <= 250`
- `expression` contains lowercase letters, digits, `+`, `-`, `*`, `(`, `)` and spaces, with no leading or trailing space.
- `0 <= evalvars.length <= 100`
- `1 <= evalvars[i].length <= 20`
- `evalvars[i]` contains only lowercase letters.
- `evalints.length == evalvars.length`
- `-100 <= evalints[i] <= 100`
