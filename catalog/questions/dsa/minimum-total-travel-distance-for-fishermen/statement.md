A river bank has `n` fishing spots in a row, numbered 1 to `n`. There are three gates. Gate `i` stands at spot `gates[i]`, and `fishermen[i]` people wait behind it. Two gates may share a spot, and a gate may have nobody waiting.

You open the gates one at a time, each once, in any order you like. When a gate opens, its fishermen go in one by one:

- Each one walks to the nearest spot that nobody has taken yet, and keeps it.
- If two free spots are equally near, they take the lower-numbered one.
- Walking from the gate at spot `g` to spot `s` costs `|g - s|`.

Everyone at a gate must have a spot before the next gate opens.

Return the smallest total distance walked, over every order you could choose.

The picture shows the last example, with the gates named A, B and C in the order they are listed.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100000`
- `gates` has exactly three values, each `1 <= gates[i] <= n`
- `fishermen` has exactly three values, each `0 <= fishermen[i]`
- There is a spot for everyone: `fishermen[0] + fishermen[1] + fishermen[2] <= n`
- The answer fits in a 64-bit integer.
