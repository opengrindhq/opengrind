Each string in `strs` has a value, worked out in one of two ways.

- If the string is made only of digits, its value is the base-ten number those digits spell. Leading zeros add nothing, so `"090"` is worth 90.
- Otherwise it contains at least one letter, and its value is its length.

Return the largest value among the strings in `strs`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= strs.length <= 100`
- `1 <= strs[i].length <= 9`
- Each `strs[i]` is made of lowercase English letters and digits only.
- The same string may appear more than once.
