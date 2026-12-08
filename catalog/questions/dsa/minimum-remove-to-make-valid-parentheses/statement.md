A string holds lowercase letters, opening brackets `(` and closing brackets `)`. Remove the fewest brackets you can, so that the brackets left over pair up properly. Letters are never removed, and they keep their order.

Return one resulting string. When more than one choice of brackets gives the fewest removals, any of those strings is correct.

A string of brackets is valid when it is empty, or it is two valid parts side by side, or it is a valid part wrapped in one matching pair of brackets. A string that is already valid needs no removals.

## Constraints

- `1 <= s.length <= 100000`
- `s` holds only lowercase English letters, `(` and `)`.
