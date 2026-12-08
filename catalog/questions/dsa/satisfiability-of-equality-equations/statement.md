You get a list of statements about single lowercase letters. Each statement has the form `x==y` or `x!=y`, where `x` and `y` are letters. The two letters may be the same.

Decide whether you can give every letter a whole number so that every statement holds at once.

Return `true` if such an assignment exists, and `false` otherwise.

## Constraints

- `1 <= equations.length <= 500`
- `equations[i].length == 4`
- `equations[i][0]` and `equations[i][3]` are lowercase letters
- `equations[i][1]` is `=` or `!`, and `equations[i][2]` is `=`
