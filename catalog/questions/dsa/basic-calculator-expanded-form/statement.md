You are given an arithmetic expression as a string, and a list of variables whose values are known. Put in the known values, multiply out the brackets, add up like terms, and return the terms that are left.

The expression holds non-negative integers, lowercase variable names, the operators `+`, `-` and `*`, and round brackets. Each of these is a token, and tokens are separated by a single space. Brackets are worked out first, then `*`, then `+` and `-`. Every operator has a left side and a right side.

The variable `evalvars[i]` has the value `evalints[i]`. Every other variable stays unknown.

<figure data-figure="question"></figure>

Return the terms as a list of strings:

- A term is its coefficient, then its unknown variables in alphabetical order, all joined by `*`. A variable that appears twice is written twice, as in `2*a*a*b`.
- A coefficient of 1 or -1 is still written. A term with no unknown variables is just its number.
- The degree of a term is how many variables it has, counting repeats. Terms with a higher degree come first.
- Terms of the same degree are ordered by their variable names, comparing one name at a time, alphabetically. The coefficient plays no part in the order.
- A term whose coefficient is 0 is left out. If no term is left, return an empty list.

Every intermediate result fits in a 32-bit signed integer.

## Constraints

- `1 <= expression.length <= 250`
- `expression` contains lowercase letters, digits, `+`, `-`, `*`, `(`, `)` and spaces, with no leading or trailing space.
- `0 <= evalvars.length <= 100`
- `1 <= evalvars[i].length <= 20`
- `evalvars[i]` contains only lowercase letters, and no name is listed twice.
- `evalints.length == evalvars.length`
- `-100 <= evalints[i] <= 100`
