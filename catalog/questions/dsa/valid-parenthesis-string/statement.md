A line of text is made of three kinds of symbol: `(`, `)` and `*`. A `*` is a wildcard. It can be read as `(`, as `)`, or as nothing at all.

The line is balanced when its brackets can be paired so that every `(` is closed by a `)` after it, and no `)` is left without a `(` before it. Choose a reading for each `*`, then check whether the line is balanced.

Return `true` if at least one choice of readings makes the line balanced, and `false` otherwise.

## Constraints

- `1 <= s.length <= 100`
- `s` contains only `(`, `)` and `*`.
