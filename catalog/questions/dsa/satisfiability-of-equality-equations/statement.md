You get a list of equations about lowercase letters. Each one is either `x==y` or `x!=y`, where `x` and `y` stand for any two letters, or the same letter twice.

`x==y` says both letters have the same number. `x!=y` says their numbers differ.

Return `true` if you can give every letter a whole number so that all the equations hold at once. Otherwise return `false`.

<figure data-figure="question"></figure>

Two letters may share a number even when no `==` asks for it.

## Constraints

- `1 <= equations.length <= 500`
- `equations[i].length == 4`
- `equations[i][0]` and `equations[i][3]` are lowercase letters
- `equations[i][1]` is `=` or `!`, and `equations[i][2]` is `=`
